namespace QueryService.InputTypes;

public record OrderInput(
    int? OrderId,
    int? CustomerId,
    DateTime? OrderDate,
    string? Status,
    string? ShippingAddress,
    string? Notes
);
