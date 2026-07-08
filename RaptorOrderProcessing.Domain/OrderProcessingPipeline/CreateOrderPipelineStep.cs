using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public class CreateOrderPipelineStep(IItemRepository itemRepository, IOrderRepository orderRepository) : IPipelineStep
{
    public async Task<OrderContext> ProcessAsync(OrderContext orderContext)
    {
        if (orderContext.Customer == null)
            throw new NullReferenceException();

        var orderRequest = orderContext.OrderRequest;
        var customer = orderContext.Customer;

        var existingOrder = await orderRepository.GetAsync(customer, orderContext.OrderRequest.Id);
        if (existingOrder != null)
            throw new ArgumentException("Order already exists");

        var lines = await itemRepository.GetOrderLinesAsync(orderRequest.Lines);
        var order = new Order(orderRequest.Id, lines);

        await orderRepository.StoreAsync(customer, order);

        return orderContext with { Order = order };
    }
}
