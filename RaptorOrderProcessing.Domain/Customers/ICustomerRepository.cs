namespace RaptorOrderProcessing.Domain.Customers;

public interface ICustomerRepository
{
    Task<ICustomer?> GetCustomerAsync(string userEmail);
    Task UpdateCustomerAsync(ICustomer customer);
    Task CreateAsync(ICustomer customer);
}
