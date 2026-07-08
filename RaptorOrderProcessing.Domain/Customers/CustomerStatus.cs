namespace RaptorOrderProcessing.Domain.Customers;

public readonly record struct CustomerStatus()
{
    public required CustomerStatusName Name { get; init; } = CustomerStatusName.Regular;
    public DateTimeOffset DateOfLastStatusBump { get; init; } = DateTimeOffset.UtcNow;
}
