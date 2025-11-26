namespace QueryService.InputTypes;

public record ProductInput(
    int? ProductId,
    string? Name,
    string? Description,
    string? Sku,
    decimal? UnitPrice,
    int? StockQuantity,
    string? Category,
    bool? IsActive
);
