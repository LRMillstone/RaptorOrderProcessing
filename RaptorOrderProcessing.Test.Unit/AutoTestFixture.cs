using AutoFixture;
using AutoFixture.Kernel;
using RaptorOrderProcessing.Domain.Customers;
using RaptorOrderProcessing.Domain.Orders;

namespace RaptorOrderProcessing.Test.Unit;

public class AutoTestFixture : Fixture
{
    public AutoTestFixture()
    {
        Customizations.Add(new TypeRelay(
            typeof(IOrder),
            typeof(Order)
        ));
        Customizations.Add(new TypeRelay(
            typeof(ICustomer),
            typeof(Customer)
        ));

        Customize<ICustomerStatusStrategy>(builder => builder
            .FromFactory(() => new DiscountCustomerStatusStrategy(CustomerStatusName.Regular, new Discount(0)))
        );

        Customize<Customer>(builder => builder
            .FromFactory(() => new Customer(
                    this.Create<string>(),
                    this.Create<CustomerStatus>(),
                    []
                )
            )
        );

        Customize<Discount>(builder => builder
            .FromFactory(() => new Discount(0)));

        Customize<OrderRequestLine>(builder => builder
            .FromFactory(() => new OrderRequestLine
            {
                ItemId = this.Create<string>(),
                Quantity = this.Create<int>(),
            })
        );

        Customize<OrderRequest>(builder => builder
            .FromFactory(() => new OrderRequest
            {
                Id = this.Create<string>(),
                UserEmail = this.Create<string>(),
                Lines = this.CreateMany<OrderRequestLine>().ToList(),
            })
        );

        Customize<OrderLine>(builder => builder
            .FromFactory(() => new OrderLine
            {
                ItemId = this.Create<string>(),
                Quantity = this.Create<int>(),
                ItemPrice = this.Create<float>(),
            })
        );
    }
}
