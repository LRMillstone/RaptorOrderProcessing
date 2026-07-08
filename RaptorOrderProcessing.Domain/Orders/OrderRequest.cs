namespace RaptorOrderProcessing.Domain.Orders;

public readonly record struct OrderRequest
{
    public string Id { get; init; }
    public required string UserEmail { get; init; }
    public required List<OrderRequestLine> Lines { get; init; }
}
