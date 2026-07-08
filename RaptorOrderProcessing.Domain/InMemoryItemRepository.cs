using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain;

public class InMemoryItemRepository : IItemRepository
{
    private readonly Dictionary<string, float> _itemPrices = new();

    public Task<List<OrderLine>> GetOrderLinesAsync(List<OrderRequestLine> orderRequestLines)
    {
        var orderLines = orderRequestLines.Select(line => new OrderLine
        {
            ItemId = line.ItemId,
            Quantity = line.Quantity,
            ItemPrice = _itemPrices[line.ItemId],
        }).ToList();

        return Task.FromResult(orderLines);
    }
}
