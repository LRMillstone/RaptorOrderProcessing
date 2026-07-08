using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.Customers;

public class DiscountCustomerStatusStrategy(CustomerStatusName statusName, Discount discount) : ICustomerStatusStrategy
{
    public CustomerStatusName Name { get; } = statusName;

    public void ApplyBenefits(IOrder order)
    {
        for (var i = 0; i < order.LineCount; i++)
        {
            var line = order[i];
            order[i] = line with { Discount = line.Discount + discount };
        }
    }
}