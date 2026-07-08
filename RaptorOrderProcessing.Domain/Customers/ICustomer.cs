using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.Customers;

public interface ICustomer
{
    string Email { get; }
    CustomerStatus Status { get; set; }
    IReadOnlyList<IOrder> ThirtyDayOrderHistory { get; }

    void AddOrderToHistory(IOrder order);
}
