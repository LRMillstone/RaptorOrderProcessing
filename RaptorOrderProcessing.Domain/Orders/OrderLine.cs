namespace RaptorOrderProcessing.Domain.Orders;

public readonly record struct OrderLine
{
    public required string ItemId { get; init; }
    public required int Quantity { get; init; }
    public required float ItemPrice { get; init; }
    public Discount Discount { get; init; }

    public float TotalPrice => Quantity * ItemPrice * (100 - Discount.DiscountInPercent) / 100f;
}