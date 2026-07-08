namespace RaptorOrderProcessing.Domain.Customers;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly Dictionary<string, ICustomer> _customers = new();

    public Task<ICustomer?> GetCustomerAsync(string userEmail)
    {
        _customers.TryGetValue(userEmail, out var customer);

        return Task.FromResult(customer);
    }

    public Task UpdateCustomerAsync(ICustomer customer)
    {
        _customers[customer.Email] = customer;

        return Task.CompletedTask;
    }

    public Task CreateAsync(ICustomer customer)
    {
        _customers.Add(customer.Email, customer);

        return Task.CompletedTask;
    }
}
