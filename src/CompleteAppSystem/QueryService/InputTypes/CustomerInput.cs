namespace QueryService.InputTypes;

public record CustomerInput(
    int? CustomerId,
    string? Name,
    string? Email,
    string? Phone,
    string? Address,
    string? City,
    string? Country
);
