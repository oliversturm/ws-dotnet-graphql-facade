using HotChocolate.Subscriptions;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using QueryService.Data;
using QueryService.InputTypes;
using QueryService.Subscriptions;

namespace QueryService.Mutations;

[ExtendObjectType(OperationTypeNames.Mutation)]
public class CustomerMutations
{
    public async Task<MutationResult<Customer>> CreateCustomerAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        CustomerInput input
    )
    {
        var entity = new Customer
        {
            Name = input.Name ?? throw new ArgumentException("Name is required"),
            Email = input.Email ?? throw new ArgumentException("Email is required"),
            Phone = input.Phone,
            Address = input.Address,
            City = input.City,
            Country = input.Country,
            CreatedDate = DateTime.UtcNow,
        };

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<Customer>.Failure(errors);
        }

        dbContext.Customers.Add(entity);
        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.CustomerChanged, entity);

        return MutationResult<Customer>.Success(entity);
    }

    public async Task<MutationResult<Customer>> UpdateCustomerAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        CustomerInput input
    )
    {
        if (input.CustomerId == null)
            return MutationResult<Customer>.NotFound();

        var entity = await dbContext.Customers.FirstOrDefaultAsync(x =>
            x.CustomerId == input.CustomerId
        );
        if (entity is null)
            return MutationResult<Customer>.NotFound();

        if (input.Name != null)
            entity.Name = input.Name;
        if (input.Email != null)
            entity.Email = input.Email;
        if (input.Phone != null)
            entity.Phone = input.Phone;
        if (input.Address != null)
            entity.Address = input.Address;
        if (input.City != null)
            entity.City = input.City;
        if (input.Country != null)
            entity.Country = input.Country;

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<Customer>.Failure(errors);
        }

        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.CustomerChanged, entity);
        await sender.SendAsync($"{SubscriptionTopics.CustomerChanged}:{entity.CustomerId}", entity);

        return MutationResult<Customer>.Success(entity);
    }

    public async Task<MutationResult<Customer>> DeleteCustomerAsync(
        int customerId,
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender
    )
    {
        var entity = await dbContext.Customers.FirstOrDefaultAsync(x =>
            x.CustomerId == customerId
        );
        if (entity is null)
            return MutationResult<Customer>.NotFound();

        dbContext.Customers.Remove(entity);
        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.CustomerChanged, entity);

        return MutationResult<Customer>.Success(entity);
    }
}

[ExtendObjectType(OperationTypeNames.Mutation)]
public class ProductMutations
{
    public async Task<MutationResult<Product>> CreateProductAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        ProductInput input
    )
    {
        var entity = new Product
        {
            Name = input.Name ?? throw new ArgumentException("Name is required"),
            Description = input.Description,
            Sku = input.Sku ?? throw new ArgumentException("Sku is required"),
            UnitPrice = input.UnitPrice ?? 0,
            StockQuantity = input.StockQuantity ?? 0,
            Category = input.Category,
            IsActive = input.IsActive ?? true,
        };

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<Product>.Failure(errors);
        }

        dbContext.Products.Add(entity);
        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.ProductChanged, entity);

        return MutationResult<Product>.Success(entity);
    }

    public async Task<MutationResult<Product>> UpdateProductAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        ProductInput input
    )
    {
        if (input.ProductId == null)
            return MutationResult<Product>.NotFound();

        var entity = await dbContext.Products.FirstOrDefaultAsync(x =>
            x.ProductId == input.ProductId
        );
        if (entity is null)
            return MutationResult<Product>.NotFound();

        if (input.Name != null)
            entity.Name = input.Name;
        if (input.Description != null)
            entity.Description = input.Description;
        if (input.Sku != null)
            entity.Sku = input.Sku;
        if (input.UnitPrice.HasValue)
            entity.UnitPrice = input.UnitPrice.Value;
        if (input.StockQuantity.HasValue)
            entity.StockQuantity = input.StockQuantity.Value;
        if (input.Category != null)
            entity.Category = input.Category;
        if (input.IsActive.HasValue)
            entity.IsActive = input.IsActive.Value;

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<Product>.Failure(errors);
        }

        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.ProductChanged, entity);
        await sender.SendAsync($"{SubscriptionTopics.ProductChanged}:{entity.ProductId}", entity);

        return MutationResult<Product>.Success(entity);
    }

    public async Task<MutationResult<Product>> DeleteProductAsync(
        int productId,
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender
    )
    {
        var entity = await dbContext.Products.FirstOrDefaultAsync(x => x.ProductId == productId);
        if (entity is null)
            return MutationResult<Product>.NotFound();

        dbContext.Products.Remove(entity);
        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.ProductChanged, entity);

        return MutationResult<Product>.Success(entity);
    }
}

[ExtendObjectType(OperationTypeNames.Mutation)]
public class OrderMutations
{
    public async Task<MutationResult<Order>> CreateOrderAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        OrderInput input
    )
    {
        var entity = new Order
        {
            CustomerId =
                input.CustomerId ?? throw new ArgumentException("CustomerId is required"),
            OrderDate = input.OrderDate ?? DateTime.UtcNow,
            Status = input.Status ?? "Pending",
            TotalAmount = 0,
            ShippingAddress = input.ShippingAddress,
            Notes = input.Notes,
        };

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<Order>.Failure(errors);
        }

        dbContext.Orders.Add(entity);
        await dbContext.SaveChangesAsync();

        // Reload with Customer navigation property for subscription
        await dbContext.Entry(entity).Reference(o => o.Customer).LoadAsync();

        await sender.SendAsync(SubscriptionTopics.OrderChanged, entity);

        return MutationResult<Order>.Success(entity);
    }

    public async Task<MutationResult<Order>> UpdateOrderAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        OrderInput input
    )
    {
        if (input.OrderId == null)
            return MutationResult<Order>.NotFound();

        var entity = await dbContext
            .Orders.Include(o => o.Customer)
            .FirstOrDefaultAsync(x => x.OrderId == input.OrderId);
        if (entity is null)
            return MutationResult<Order>.NotFound();

        if (input.CustomerId.HasValue)
            entity.CustomerId = input.CustomerId.Value;
        if (input.OrderDate.HasValue)
            entity.OrderDate = input.OrderDate.Value;
        if (input.Status != null)
            entity.Status = input.Status;
        if (input.ShippingAddress != null)
            entity.ShippingAddress = input.ShippingAddress;
        if (input.Notes != null)
            entity.Notes = input.Notes;

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<Order>.Failure(errors);
        }

        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.OrderChanged, entity);
        await sender.SendAsync($"{SubscriptionTopics.OrderChanged}:{entity.OrderId}", entity);

        return MutationResult<Order>.Success(entity);
    }

    public async Task<MutationResult<Order>> DeleteOrderAsync(
        int orderId,
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender
    )
    {
        var entity = await dbContext
            .Orders.Include(o => o.Customer)
            .FirstOrDefaultAsync(x => x.OrderId == orderId);
        if (entity is null)
            return MutationResult<Order>.NotFound();

        dbContext.Orders.Remove(entity);
        await dbContext.SaveChangesAsync();
        await sender.SendAsync(SubscriptionTopics.OrderChanged, entity);

        return MutationResult<Order>.Success(entity);
    }
}

[ExtendObjectType(OperationTypeNames.Mutation)]
public class OrderLineMutations
{
    public async Task<MutationResult<OrderLine>> CreateOrderLineAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        OrderLineInput input
    )
    {
        var entity = new OrderLine
        {
            OrderId = input.OrderId ?? throw new ArgumentException("OrderId is required"),
            ProductId = input.ProductId ?? throw new ArgumentException("ProductId is required"),
            Quantity = input.Quantity ?? 1,
            UnitPrice = input.UnitPrice ?? 0,
        };

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<OrderLine>.Failure(errors);
        }

        dbContext.OrderLines.Add(entity);
        await dbContext.SaveChangesAsync();

        // Update order total
        await UpdateOrderTotalAsync(dbContext, entity.OrderId);

        // Reload with Product navigation property for subscription
        await dbContext.Entry(entity).Reference(ol => ol.Product).LoadAsync();

        await sender.SendAsync(SubscriptionTopics.OrderLineChanged, entity);

        return MutationResult<OrderLine>.Success(entity);
    }

    public async Task<MutationResult<OrderLine>> UpdateOrderLineAsync(
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender,
        OrderLineInput input
    )
    {
        if (input.OrderLineId == null)
            return MutationResult<OrderLine>.NotFound();

        var entity = await dbContext
            .OrderLines.Include(ol => ol.Product)
            .FirstOrDefaultAsync(x => x.OrderLineId == input.OrderLineId);
        if (entity is null)
            return MutationResult<OrderLine>.NotFound();

        if (input.ProductId.HasValue)
            entity.ProductId = input.ProductId.Value;
        if (input.Quantity.HasValue)
            entity.Quantity = input.Quantity.Value;
        if (input.UnitPrice.HasValue)
            entity.UnitPrice = input.UnitPrice.Value;

        var errors = dbContext.CheckDbConstraints(entity);
        if (errors != null)
        {
            return MutationResult<OrderLine>.Failure(errors);
        }

        await dbContext.SaveChangesAsync();

        // Update order total
        await UpdateOrderTotalAsync(dbContext, entity.OrderId);

        await sender.SendAsync(SubscriptionTopics.OrderLineChanged, entity);
        await sender.SendAsync(
            $"{SubscriptionTopics.OrderLineChanged}:{entity.OrderLineId}",
            entity
        );

        return MutationResult<OrderLine>.Success(entity);
    }

    public async Task<MutationResult<OrderLine>> DeleteOrderLineAsync(
        int orderLineId,
        OriginalDatabaseContext dbContext,
        [Service] ITopicEventSender sender
    )
    {
        var entity = await dbContext
            .OrderLines.Include(ol => ol.Product)
            .FirstOrDefaultAsync(x => x.OrderLineId == orderLineId);
        if (entity is null)
            return MutationResult<OrderLine>.NotFound();

        var orderId = entity.OrderId;
        dbContext.OrderLines.Remove(entity);
        await dbContext.SaveChangesAsync();

        // Update order total
        await UpdateOrderTotalAsync(dbContext, orderId);

        await sender.SendAsync(SubscriptionTopics.OrderLineChanged, entity);

        return MutationResult<OrderLine>.Success(entity);
    }

    private static async Task UpdateOrderTotalAsync(OriginalDatabaseContext dbContext, int orderId)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order != null)
        {
            order.TotalAmount = await dbContext
                .OrderLines.Where(ol => ol.OrderId == orderId)
                .SumAsync(ol => ol.Quantity * ol.UnitPrice);
            await dbContext.SaveChangesAsync();
        }
    }
}
