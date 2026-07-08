namespace RaptorOrderProcessing.Domain.Customers;

public interface ICustomerStatusStrategyFactory
{
    ICustomerStatusStrategy Create(CustomerStatusName statusName);
}