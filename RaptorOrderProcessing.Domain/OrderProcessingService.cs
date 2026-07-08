using RaptorOrderProcessing.Domain.OrderProcessingPipeline;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain;

public class OrderProcessingService(
    IEnumerable<IPipelineStep> pipelineSteps,
    ITransactionFactory transactionFactory) :
    IOrderProcessingService
{
    private readonly List<IPipelineStep> _pipelineSteps = pipelineSteps.ToList();

    public async Task ProcessAsync(OrderRequest orderRequest)
    {
        var orderContext = new OrderContext
        {
            OrderRequest = orderRequest,
        };

        using var transaction = transactionFactory.CreateTransaction();
        try
        {
            foreach (var pipelineStep in _pipelineSteps)
                orderContext = await pipelineStep.ProcessAsync(orderContext);

            transaction.Commit();
        }
        catch (Exception)
        {
            transaction.Rollback();
            throw;
        }
    }
}
