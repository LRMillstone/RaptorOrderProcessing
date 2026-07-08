using AutoFixture;
using NSubstitute;
using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.OrderProcessingPipeline;
using RaptorOrderProcessing.Domain.Orders;
using Shouldly;

namespace RaptorOrderProcessing.Test.Unit.Tests;

public class CalculateCustomerStatusPipelineStepTests
{
    private readonly IFixture _fixture = new AutoTestFixture();

    private readonly IPipelineStep _calculateCustomerStatusPipelineStep;

    private readonly ICustomer _customer;
    private readonly OrderContext _orderContext;

    public CalculateCustomerStatusPipelineStepTests()
    {
        _customer = _fixture.Build<Customer>()
            .With(customer => customer.Status, new CustomerStatus
            {
                Name = CustomerStatusName.Regular,
            })
            .Create();

        _calculateCustomerStatusPipelineStep =
            new CalculateCustomerStatusPipelineStep(Substitute.For<ICustomerRepository>());

        _orderContext = new OrderContext
        {
            OrderRequest = default,
            Customer = _customer,
            Order = CreateOrder(),
        };
    }

    [Fact]
    public async Task GetStatus_WhenRegularCustomerHasOnlyPlaceOneOrder_ShouldGetRegularStrategy()
    {
        var order = CreateOrder(new OrderLine
        {
            ItemId = _fixture.Create<string>(),
            Quantity = 1,
            ItemPrice = 999,
        });
        var orderContext = _orderContext with { Order = order };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(orderContext);

        _customer.Status.Name.ShouldBe(CustomerStatusName.Regular);
    }

    [Fact]
    public async Task GetStatus_WhenRegularCustomerHasPlaceTwoOrderWorthLessThen300_ShouldGetRegularStrategy()
    {
        var order = CreateOrder(new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 1,
                ItemPrice = 199,
            },
            new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 1,
                ItemPrice = 100,
            }
        );
        var orderContext = _orderContext with { Order = order };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(orderContext);

        _customer.Status.Name.ShouldBe(CustomerStatusName.Regular);
    }

    [Fact]
    public async Task GetStatus_WhenRegularCustomerCanUpgrade_ShouldCreateSilverStrategy()
    {
        // order1 has TotalPrice 200
        var order1 = CreateOrder(
            new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 1,
                ItemPrice = 200,
                Discount = new Discount(10),
            },
            new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 2,
                ItemPrice = 10,
            }
        );
        // order2 has TotalPrice 100
        var order2 = CreateOrder(new OrderLine
        {
            ItemId = _fixture.Create<string>(),
            Quantity = 1,
            ItemPrice = 100,
        });
        _customer.AddOrderToHistory(order1);
        var orderContext = _orderContext with { Order = order2 };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(orderContext);

        _customer.Status.Name.ShouldBe(CustomerStatusName.Silver);
    }

    [Fact]
    public async Task GetStatus_WhenSilverCustomerCanUpgrade_ShouldCreateGoldStrategy()
    {
        var order = CreateOrder(
            new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 1,
                ItemPrice = 600,
            }
        );
        var orderContext = _orderContext with { Order = order };
        _customer.Status = new CustomerStatus
        {
            Name = CustomerStatusName.Silver,
            DateOfLastStatusBump = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(7.1)),
        };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(orderContext);

        _customer.Status.Name.ShouldBe(CustomerStatusName.Gold);
    }


    [Fact]
    public async Task GetStatus_WhenSilverCustomerHaveMadeOrderForLessThan600_ShouldCreateSilverStrategy()
    {
        var order = CreateOrder(
            new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 1,
                ItemPrice = 599,
            }
        );
        var orderContext = _orderContext with { Order = order };
        _customer.Status = new CustomerStatus
        {
            Name = CustomerStatusName.Silver,
            DateOfLastStatusBump = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(7.1)),
        };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(orderContext);

        _customer.Status.Name.ShouldBe(CustomerStatusName.Silver);
    }

    [Fact]
    public async Task GetStatus_WhenItIsLessThan7DaysSinceSilverCustomerLastBump_ShouldCreateSilverStrategy()
    {
        var order = CreateOrder(
            new OrderLine
            {
                ItemId = _fixture.Create<string>(),
                Quantity = 1,
                ItemPrice = 600,
            }
        );
        var orderContext = _orderContext with { Order = order };
        _customer.Status = new CustomerStatus
        {
            Name = CustomerStatusName.Silver,
            DateOfLastStatusBump = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(6.9)),
        };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(orderContext);

        _customer.Status.Name.ShouldBe(CustomerStatusName.Silver);
    }

    [Theory]
    [InlineData(CustomerStatusName.Silver)]
    [InlineData(CustomerStatusName.Gold)]
    public async Task GetStatus_CustomerShouldNotBeDowngradedFromAStatus(
        CustomerStatusName statusName)
    {
        _customer.Status = new CustomerStatus
        {
            Name = statusName,
        };

        await _calculateCustomerStatusPipelineStep.ProcessAsync(_orderContext);

        _customer.Status.Name.ShouldBe(statusName);
    }

    private IOrder CreateOrder(params IEnumerable<OrderLine> orderLine)
    {
        return new Order(
            _fixture.Create<string>(),
            orderLine.ToList());
    }
}
