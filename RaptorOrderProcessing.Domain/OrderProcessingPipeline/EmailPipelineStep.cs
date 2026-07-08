namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public class EmailPipelineStep(IEmailService emailService) : IPipelineStep
{
    public async Task<OrderContext> ProcessAsync(OrderContext orderContext)
    {
        if (orderContext.Customer == null)
            throw new NullReferenceException();

        if (orderContext.Order == null)
            throw new NullReferenceException();
        
        var customer = orderContext.Customer;
        var order = orderContext.Order;

        await emailService.SendConfirmationAsync(customer, order);

        return orderContext;
    }
}