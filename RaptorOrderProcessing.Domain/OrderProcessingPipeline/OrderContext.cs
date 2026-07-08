using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Domain.OrderProcessingPipeline;

public readonly record struct OrderContext
{
    public required OrderRequest OrderRequest { get; init; }
    public ICustomer? Customer { get; init; }
    public IOrder? Order { get; init; }
}
