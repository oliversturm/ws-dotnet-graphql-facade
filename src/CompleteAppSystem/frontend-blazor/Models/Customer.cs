namespace frontend_blazor.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime? CreatedDate { get; set; }
}

public class CustomersResponse
{
    public PagedCustomers? Customers { get; set; }
}

public class PagedCustomers
{
    public List<Customer>? Items { get; set; }
    public PageInfo? PageInfo { get; set; }
    public int TotalCount { get; set; }
}

public class PageInfo
{
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}
