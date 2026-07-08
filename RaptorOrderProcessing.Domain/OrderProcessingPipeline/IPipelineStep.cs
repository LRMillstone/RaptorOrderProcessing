namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public interface IPipelineStep
{
    Task<OrderContext> ProcessAsync(OrderContext orderContext);
}
