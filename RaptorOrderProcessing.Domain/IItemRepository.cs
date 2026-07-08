using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain;

public interface IItemRepository
{
    Task<List<OrderLine>> GetOrderLinesAsync(List<OrderRequestLine> orderRequestLines);
}