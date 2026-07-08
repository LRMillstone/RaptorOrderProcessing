using AutoFixture;
using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;
using Shouldly;

namespace RaptorOrderProcessing.Test.Unit.Tests;

public class CustomerStatusStrategyFactoryTests
{
    private readonly ICustomerStatusStrategyFactory _customerStatusStrategyFactory = new CustomerStatusStrategyFactory();
    private readonly IOrder _order = new AutoTestFixture().Create<IOrder>();

    [Theory]
    [InlineData(CustomerStatusName.Regular, 0)]
    [InlineData(CustomerStatusName.Silver, 10)]
    [InlineData(CustomerStatusName.Gold, 15)]
    public void ApplyBenefits_ShouldApplyDiscountAccordingToCustomerStatus(
        CustomerStatusName expectedStatusName,
        int expectedDiscount)
    {
        var strategy = _customerStatusStrategyFactory.Create(expectedStatusName);

        strategy.ApplyBenefits(_order);

        strategy.Name.ShouldBe(expectedStatusName);
        var lines = _order.ToList();
        lines.Count.ShouldBeGreaterThan(0);
        lines.ShouldAllBe(line => line.Discount == new Discount(expectedDiscount));
    }
}