using RaptorOrderProcessing.Domain.Customers;

namespace RaptorOrderProcessing.Domain.Orders;

public interface IOrderRepository
{
    Task StoreAsync(ICustomer customer, IOrder order);
}
