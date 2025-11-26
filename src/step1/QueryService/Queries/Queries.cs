using HotChocolate.Data;
using HotChocolate.Resolvers;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
//using QueryService.Data;

// namespace QueryService.Queries;
//
// [ExtendObjectType(OperationTypeNames.Query)]
// public class CustomerQueries
// {
//     // [UseOffsetPaging(IncludeTotalCount = true)]
//     // [UseProjection]
//     // [UseFiltering]
//     // [UseSorting]
//     public IQueryable<Customer> GetCustomers(OriginalDatabaseContext dbContext) => dbContext.Customers;
//
//     // [UseProjection]
//     // public async Task<Customer?> GetCustomerById(
//     //     int customerId,
//     //     IResolverContext context,
//     //     OriginalDatabaseContext dbContext
//     // )
//     // {
//     //     Console.WriteLine($"[GraphQL Query] GetCustomerById called for CustomerId={customerId}");
//     //     return await dbContext
//     //         .Customers.WithIncludesFromGraphQL(context, dbContext)
//     //         .FirstOrDefaultAsync(c => c.CustomerId == customerId);
//     // }
// }
//
// [ExtendObjectType(OperationTypeNames.Query)]
// public class ProductQueries
// {
//     [UseOffsetPaging(IncludeTotalCount = true)]
//     [UseProjection]
//     [UseFiltering]
//     [UseSorting]
//     public IQueryable<Product> GetProducts(OriginalDatabaseContext dbContext) => dbContext.Products;
//
//     [UseProjection]
//     public async Task<Product?> GetProductById(
//         int productId,
//         IResolverContext context,
//         OriginalDatabaseContext dbContext
//     ) =>
//         await dbContext
//             .Products.WithIncludesFromGraphQL(context, dbContext)
//             .FirstOrDefaultAsync(p => p.ProductId == productId);
// }
//
// [ExtendObjectType(OperationTypeNames.Query)]
// public class OrderQueries
// {
//     [UseOffsetPaging(IncludeTotalCount = true)]
//     [UseProjection]
//     [UseFiltering]
//     [UseSorting]
//     public IQueryable<Order> GetOrders(OriginalDatabaseContext dbContext) => dbContext.Orders;
//
//     [UseProjection]
//     public async Task<Order?> GetOrderById(
//         int orderId,
//         IResolverContext context,
//         OriginalDatabaseContext dbContext
//     ) =>
//         await dbContext
//             .Orders.WithIncludesFromGraphQL(context, dbContext)
//             .FirstOrDefaultAsync(o => o.OrderId == orderId);
//
//     [UseOffsetPaging(IncludeTotalCount = true)]
//     [UseProjection]
//     [UseFiltering]
//     [UseSorting]
//     public IQueryable<Order> GetOrdersByCustomer(int customerId, OriginalDatabaseContext dbContext) =>
//         dbContext.Orders.Where(o => o.CustomerId == customerId);
// }
//
// [ExtendObjectType(OperationTypeNames.Query)]
// public class OrderLineQueries
// {
//     [UseOffsetPaging(IncludeTotalCount = true)]
//     [UseProjection]
//     [UseFiltering]
//     [UseSorting]
//     public IQueryable<OrderLine> GetOrderLines(OriginalDatabaseContext dbContext) => dbContext.OrderLines;
//
//     [UseProjection]
//     public async Task<OrderLine?> GetOrderLineById(
//         int orderLineId,
//         IResolverContext context,
//         OriginalDatabaseContext dbContext
//     ) =>
//         await dbContext
//             .OrderLines.WithIncludesFromGraphQL(context, dbContext)
//             .FirstOrDefaultAsync(ol => ol.OrderLineId == orderLineId);
//
//     [UseOffsetPaging(IncludeTotalCount = true)]
//     [UseProjection]
//     [UseFiltering]
//     [UseSorting]
//     public IQueryable<OrderLine> GetOrderLinesByOrder(int orderId, OriginalDatabaseContext dbContext) =>
//         dbContext.OrderLines.Where(ol => ol.OrderId == orderId);
// }

