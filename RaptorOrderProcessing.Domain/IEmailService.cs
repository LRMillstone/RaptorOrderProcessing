using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain;

public interface IEmailService
{
    Task SendConfirmationAsync(ICustomer customer, IOrder order);
}
