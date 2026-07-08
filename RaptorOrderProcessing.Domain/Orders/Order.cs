using System.Collections;

namespace RaptorOrderProcessing.Domain.Orders;

public class Order(string id, List<OrderLine> orderLines) : IOrder
{
    public string Id { get; } = id;
    public int LineCount => orderLines.Count;
    public float TotalPrice => orderLines.Sum(line => line.TotalPrice);

    public OrderLine this[int index]
    {
        get => orderLines[index];
        set => orderLines[index] = value;
    }

    public IEnumerator<OrderLine> GetEnumerator()
    {
        return orderLines.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
