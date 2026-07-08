using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public class CalculateCustomerStatusPipelineStep(ICustomerRepository customerRepository) : IPipelineStep
{
    private const int SilverPromotionOrderCount = 2;
    private const int SilverPromotionOrderTotal = 300;
    private const int GoldPromotionOrderTotal = 600;
    private static readonly TimeSpan StatusPromotionInterval = TimeSpan.FromDays(7);
    
    public async Task<OrderContext> ProcessAsync(OrderContext orderContext)
    {
        if (orderContext.Customer == null)
            throw new NullReferenceException();

        if (orderContext.Order == null)
            throw new NullReferenceException();
        
        var customer = orderContext.Customer;
        var newOrder = orderContext.Order;
        
        var newStausName = GetStatusName(customer, newOrder);

        if (newStausName != customer.Status.Name)
        {
            customer.Status = new CustomerStatus
            {
                Name = newStausName,
            };
            await customerRepository.UpdateCustomerAsync(customer);
        }

        return orderContext;
    }
    
    private static CustomerStatusName GetStatusName(ICustomer customer, IOrder newOrder)
    {
        var orderHistory = customer.ThirtyDayOrderHistory.ToList();
        orderHistory.Add(newOrder);
        
        var thirtyDayOrderCount = orderHistory.Count;
        var thirtyDayPaymentTotal = orderHistory.Sum(order => order.TotalPrice);
        var daysSpendInCurrentStatus = DateTimeOffset.UtcNow - customer.Status.DateOfLastStatusBump;

        var canUpgradeFromRegularToSilver = thirtyDayOrderCount >= SilverPromotionOrderCount &&
                                            thirtyDayPaymentTotal >= SilverPromotionOrderTotal;
        var canUpgradeFromSilverToGold = thirtyDayPaymentTotal >= GoldPromotionOrderTotal &&
                                         daysSpendInCurrentStatus >= StatusPromotionInterval;
        return customer.Status.Name switch
        {
            CustomerStatusName.Regular when canUpgradeFromRegularToSilver => CustomerStatusName.Silver,
            CustomerStatusName.Regular => CustomerStatusName.Regular,
            CustomerStatusName.Silver when canUpgradeFromSilverToGold => CustomerStatusName.Gold,
            CustomerStatusName.Silver => CustomerStatusName.Silver,
            CustomerStatusName.Gold => CustomerStatusName.Gold,
            _ => throw new ArgumentOutOfRangeException($"Unknown {nameof(CustomerStatusName)} `{customer.Status.Name}"),
        };
    }
}