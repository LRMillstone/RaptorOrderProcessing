using RaptorOrderProcessing.Domain.Customers;

namespace RaptorOrderProcessing.Domain.Orders;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<(string CustomerEmail, string OrderId), IOrder> _orders = new();

    public Task StoreAsync(ICustomer customer, IOrder order)
    {
        _orders[(customer.Email, order.Id)] = order;

        return Task.CompletedTask;
    }
}
