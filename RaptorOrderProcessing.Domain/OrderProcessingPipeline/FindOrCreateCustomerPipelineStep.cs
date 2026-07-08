using RaptorOrderProcessing.Domain.Customers;

namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public class FindOrCreateCustomerPipelineStep(ICustomerRepository customerRepository) : IPipelineStep
{
    public async Task<OrderContext> ProcessAsync(OrderContext orderContext)
    {
        var orderRequest = orderContext.OrderRequest;
        var customer = await customerRepository.GetCustomerAsync(orderRequest.UserEmail) ??
                       await CreateCustomerAsync(orderRequest.UserEmail);

        return orderContext with { Customer = customer };
    }

    private async Task<ICustomer> CreateCustomerAsync(string userEmail)
    {
        var status = new CustomerStatus
        {
            Name = CustomerStatusName.Regular,
        };
        var customer = new Customer(userEmail, status);

        await customerRepository.CreateAsync(customer);

        return customer;
    }
}
