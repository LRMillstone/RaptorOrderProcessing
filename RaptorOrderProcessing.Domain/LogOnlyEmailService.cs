using Microsoft.Extensions.Logging;
using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain;

public class LogOnlyEmailService(ILogger<LogOnlyEmailService> logger) : IEmailService
{
    public Task SendConfirmationAsync(ICustomer customer, IOrder order)
    {
        var stringOrder = FormatAsString(order);
        logger.LogInformation("{CustomerMail} placed order {Order}", customer.Email, stringOrder);

        return Task.CompletedTask;
    }

    private static string FormatAsString(IOrder order)
    {
        var lineAsStrings = order.Select(line => line.ToString());
        return $"{{{lineAsStrings}}}";
    }
}
