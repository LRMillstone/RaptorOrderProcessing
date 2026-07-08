using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.Customers;

public class CustomerStatusStrategyFactory : ICustomerStatusStrategyFactory
{
    public ICustomerStatusStrategy Create(CustomerStatusName statusName)
    {
        var discount = statusName switch
        {
            CustomerStatusName.Regular => new Discount(0),
            CustomerStatusName.Silver => new Discount(10),
            CustomerStatusName.Gold => new Discount(15),
            _ => throw new ArgumentOutOfRangeException($"Unknown {nameof(CustomerStatusName)} `{statusName}"),
        };

        return new DiscountCustomerStatusStrategy(statusName, discount);
    }
}