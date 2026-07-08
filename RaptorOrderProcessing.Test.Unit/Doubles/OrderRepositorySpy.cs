using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Test.Unit.Doubles;

public class OrderRepositorySpy : IOrderRepository
{
    private readonly IOrderRepository _orderRepository = new InMemoryOrderRepository();

    public IOrder? LastStoredOrder { get; set; }

    public async Task StoreAsync(ICustomer customer, IOrder order)
    {
        LastStoredOrder = order;

        await _orderRepository.StoreAsync(customer, order);
    }

    public async Task<IOrder?> GetAsync(ICustomer customer, string orderId)
    {
        return await _orderRepository.GetAsync(customer, orderId);
    }
}
