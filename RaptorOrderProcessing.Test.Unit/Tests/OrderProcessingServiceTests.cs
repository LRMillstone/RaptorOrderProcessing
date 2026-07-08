using System.Data;
using AutoFixture;
using NSubstitute;
using RaptorOrderProcessing.Domain;
using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.OrderProcessingPipeline;
using RaptorOrderProcessing.Domain.Orders;
using RaptorOrderProcessing.Test.Unit.Doubles;
using Shouldly;

namespace RaptorOrderProcessing.Test.Unit.Tests;

public class OrderProcessingServiceTests
{
    private readonly IFixture _fixture = new AutoTestFixture();

    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly IItemRepository _itemRepository = Substitute.For<IItemRepository>();
    private readonly OrderRepositorySpy _orderRepository = new();
    private readonly IEmailService _emailService = Substitute.For<IEmailService>();
    private readonly ITransactionFactory _transactionFactory = Substitute.For<ITransactionFactory>();
    private readonly IOrderProcessingService _orderProcessingService;

    private readonly OrderRequest _orderRequest;
    private readonly List<OrderLine> _orderLines;
    private readonly ICustomer _customer;

    public OrderProcessingServiceTests()
    {
        var pipeline = new IPipelineStep[]
        {
            new FindOrCreateCustomerPipelineStep(_customerRepository),
            new CreateOrderPipelineStep(_itemRepository, _orderRepository),
            new ApplyCustomerBenefitsPipelineStep(new CustomerStatusStrategyFactory()),
            new CalculateCustomerStatusPipelineStep(_customerRepository),
            new EmailPipelineStep(_emailService),
        };

        _orderProcessingService = new OrderProcessingService(
            pipeline,
            Substitute.For<ITransactionFactory>());

        _orderRequest = _fixture.Create<OrderRequest>();
        _orderLines = _fixture.CreateMany<OrderLine>().ToList();
        _customer = _fixture.Create<Customer>();

        _itemRepository
            .GetOrderLinesAsync(_orderRequest.Lines)
            .Returns(_orderLines);
        _customerRepository
            .GetCustomerAsync(_orderRequest.UserEmail)
            .Returns(_customer);
        _transactionFactory
            .CreateTransaction()
            .Returns(Substitute.For<IDbTransaction>());
    }

    [Fact]
    public async Task Process_WhenCustomerDoesNotExists_ShouldCreateCustomer()
    {
        _customerRepository
            .GetCustomerAsync(_orderRequest.UserEmail)
            .Returns(Task.FromResult<ICustomer?>(null));

        await _orderProcessingService.ProcessAsync(_orderRequest);

        await _customerRepository
            .Received()
            .CreateAsync(Arg.Is<ICustomer>(customer => customer.Email == _orderRequest.UserEmail));
    }

    [Fact]
    public async Task Process_WhenCustomerExists_ShouldFetchItFromRepository()
    {
        await _orderProcessingService.ProcessAsync(_orderRequest);

        await _customerRepository
            .Received()
            .GetCustomerAsync(_orderRequest.UserEmail);
    }

    [Fact]
    public async Task Process_ShouldStoreOrderInOrderRepository()
    {
        await _orderProcessingService.ProcessAsync(_orderRequest);

        var order = _orderRepository.LastStoredOrder;
        order.ShouldNotBeNull();
        order.Id.ShouldBe(_orderRequest.Id);
        order.ToList().ShouldBeEquivalentTo(_orderLines);
    }

    [Fact]
    public async Task Process_ShouldSendEmail()
    {
        await _orderProcessingService.ProcessAsync(_orderRequest);

        var order = _orderRepository.LastStoredOrder;
        order.ShouldNotBeNull();
        await _emailService.Received().SendConfirmationAsync(_customer, order);
    }

    [Theory]
    [InlineData(CustomerStatusName.Silver, 10)]
    [InlineData(CustomerStatusName.Gold, 15)]
    public async Task Process_ShouldApplyCustomerStatusBenefits(CustomerStatusName statusName, int expectedDiscount)
    {
        _customer.Status = new CustomerStatus
        {
            Name = statusName,
        };

        await _orderProcessingService.ProcessAsync(_orderRequest);

        var order = _orderRepository.LastStoredOrder;
        order.ShouldNotBeNull();
        var lines = order.ToList();
        lines.ShouldAllBe(line => line.Discount == new Discount(expectedDiscount));
    }

    [Fact]
    public async Task Process_WhenSendingTheSameOrderTwice_ShouldStopThePipelineOnTheSecondExecution()
    {
        var process = () => _orderProcessingService.ProcessAsync(_orderRequest);

        await process.ShouldNotThrowAsync();
        await process.ShouldThrowAsync<Exception>();
    }
}
