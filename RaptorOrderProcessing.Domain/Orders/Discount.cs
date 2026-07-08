namespace RaptorOrderProcessing.Domain.Orders;

public readonly record struct Discount
{
    public int DiscountInPercent { get; }

    public Discount(int discountInPercent)
    {
        DiscountInPercent = int.Clamp(discountInPercent, 0,  100);
    }

    public static Discount operator +(Discount discount1, Discount discount2)
    {
        // Discount constructor clamps discount to [0, 100]
        return new Discount(discount1.DiscountInPercent + discount2.DiscountInPercent);
    }
}