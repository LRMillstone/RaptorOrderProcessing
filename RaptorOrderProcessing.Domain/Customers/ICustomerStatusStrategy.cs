using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.Customers;

public interface ICustomerStatusStrategy
{
    CustomerStatusName Name { get; }

    void ApplyBenefits(IOrder order);
}