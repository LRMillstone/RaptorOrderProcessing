using RaptorOrderProcessing.Domain.Customers;

namespace RaptorOrderProcessing.Domain.Orders;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<(string CustomerEmail, string OrderId), IOrder> _orders = new();

    public Task StoreAsync(ICustomer customer, IOrder order)
    {
        _orders.Add((customer.Email, order.Id), order);

        return Task.CompletedTask;
    }

    public Task<IOrder?> GetAsync(ICustomer customer, string orderId)
    {
        _orders.TryGetValue((customer.Email, orderId), out var order);

        return Task.FromResult(order);
    }
}
