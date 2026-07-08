using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.Customers;

public class Customer(string email, CustomerStatus customerStatus, IEnumerable<IOrder> thirtyDayOrderHistory) : ICustomer
{
    private readonly List<IOrder> _thirtyDayOrderHistory = thirtyDayOrderHistory.ToList();

    public string Email { get; } = email;
    public CustomerStatus Status { get; set; } = customerStatus;
    public IReadOnlyList<IOrder> ThirtyDayOrderHistory => _thirtyDayOrderHistory;

    public Customer(string email, CustomerStatus customerStatus) : this(email, customerStatus, [])
    {

    }

    public void AddOrderToHistory(IOrder order)
    {
        _thirtyDayOrderHistory.Add(order);
    }
}
