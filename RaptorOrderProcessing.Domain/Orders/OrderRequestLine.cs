namespace RaptorOrderProcessing.Domain.Orders;

public readonly record struct OrderRequestLine
{
    public required string ItemId { get; init; }
    public required int Quantity { get; init; }
}
