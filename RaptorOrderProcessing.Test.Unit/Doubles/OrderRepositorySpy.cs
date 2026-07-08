using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Test.Unit.Doubles;

public class OrderRepositorySpy : IOrderRepository
{
    public IOrder? LastStoredOrder { get; set; }

    public Task StoreAsync(ICustomer customer, IOrder order)
    {
        LastStoredOrder = order;

        return Task.CompletedTask;
    }
}
