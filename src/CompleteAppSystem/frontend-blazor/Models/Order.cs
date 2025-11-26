namespace frontend_blazor.Models;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public string? Status { get; set; }
    public decimal? TotalAmount { get; set; }
    public Customer? Customer { get; set; }
}

public class OrderLine
{
    public int OrderLineId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? LineTotal { get; set; }
    public Product? Product { get; set; }
}

public class OrdersResponse
{
    public PagedOrders? Orders { get; set; }
}

public class PagedOrders
{
    public List<Order>? Items { get; set; }
    public PageInfo? PageInfo { get; set; }
    public int TotalCount { get; set; }
}

public class OrderDetailResponse
{
    public Order? Order { get; set; }
}

public class OrderLinesResponse
{
    public PagedOrderLines? OrderLinesByOrder { get; set; }
}

public class PagedOrderLines
{
    public List<OrderLine>? Items { get; set; }
    public PageInfo? PageInfo { get; set; }
}
