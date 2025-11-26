using HotChocolate;
using HotChocolate.Types;
using QueryService.Data;

namespace QueryService.Subscriptions;

[ExtendObjectType(OperationTypeNames.Subscription)]
public class CustomerSubscriptions
{
    [Subscribe]
    [Topic(SubscriptionTopics.CustomerChanged)]
    public Customer CustomerChanged([EventMessage] Customer customer) => customer;

    [Subscribe]
    [Topic($"{SubscriptionTopics.CustomerChanged}:{{customerId}}")]
    public Customer CustomerChangedById(int customerId, [EventMessage] Customer customer) =>
        customer;
}

[ExtendObjectType(OperationTypeNames.Subscription)]
public class ProductSubscriptions
{
    [Subscribe]
    [Topic(SubscriptionTopics.ProductChanged)]
    public Product ProductChanged([EventMessage] Product product) => product;

    [Subscribe]
    [Topic($"{SubscriptionTopics.ProductChanged}:{{productId}}")]
    public Product ProductChangedById(int productId, [EventMessage] Product product) => product;
}

[ExtendObjectType(OperationTypeNames.Subscription)]
public class OrderSubscriptions
{
    [Subscribe]
    [Topic(SubscriptionTopics.OrderChanged)]
    public Order OrderChanged([EventMessage] Order order) => order;

    [Subscribe]
    [Topic($"{SubscriptionTopics.OrderChanged}:{{orderId}}")]
    public Order OrderChangedById(int orderId, [EventMessage] Order order) => order;
}

[ExtendObjectType(OperationTypeNames.Subscription)]
public class OrderLineSubscriptions
{
    [Subscribe]
    [Topic(SubscriptionTopics.OrderLineChanged)]
    public OrderLine OrderLineChanged([EventMessage] OrderLine orderLine) => orderLine;

    [Subscribe]
    [Topic($"{SubscriptionTopics.OrderLineChanged}:{{orderLineId}}")]
    public OrderLine OrderLineChangedById(int orderLineId, [EventMessage] OrderLine orderLine) =>
        orderLine;
}
