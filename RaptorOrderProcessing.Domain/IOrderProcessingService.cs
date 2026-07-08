using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain;

public interface IOrderProcessingService
{
    Task ProcessAsync(OrderRequest orderRequest);
}