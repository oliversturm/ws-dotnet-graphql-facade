namespace QueryService.InputTypes;

public record OrderLineInput(int? OrderLineId, int? OrderId, int? ProductId, int? Quantity, decimal? UnitPrice);
