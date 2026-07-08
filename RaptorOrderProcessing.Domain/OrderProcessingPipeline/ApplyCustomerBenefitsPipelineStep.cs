using RaptorOrderProcessing.Domain.Customers;

namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public class ApplyCustomerBenefitsPipelineStep(ICustomerStatusStrategyFactory customerStatusStrategyFactory) :
    IPipelineStep
{
    public Task<OrderContext> ProcessAsync(OrderContext orderContext)
    {
        if (orderContext.Customer == null)
            throw new NullReferenceException();

        if (orderContext.Order == null)
            throw new NullReferenceException();

        var customer = orderContext.Customer;
        var customerStatusStrategy = customerStatusStrategyFactory.Create(customer.Status.Name);

        var order = orderContext.Order;
        customerStatusStrategy.ApplyBenefits(order);

        return Task.FromResult(orderContext);
    }
}
