namespace frontend_blazor.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; }
}

public class ProductsResponse
{
    public PagedProducts? Products { get; set; }
}

public class PagedProducts
{
    public List<Product>? Items { get; set; }
    public PageInfo? PageInfo { get; set; }
    public int TotalCount { get; set; }
}

public class ProductDetailResponse
{
    public Product? Product { get; set; }
}
