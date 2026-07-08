using RaptorOrderProcessing.Domain.Customers;

namespace RaptorOrderProcessing.Domain.Orders;

public interface IOrderRepository
{
    Task StoreAsync(ICustomer customer, IOrder order);
    Task<IOrder?> GetAsync(ICustomer customer, string orderId);
}
