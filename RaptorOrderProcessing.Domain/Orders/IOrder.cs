namespace RaptorOrderProcessing.Domain.Orders;

public interface IOrder : IEnumerable<OrderLine>
{
    string Id { get; }

    int LineCount { get; }
    float TotalPrice { get; }

    OrderLine this[int index] { get; set; }
}
