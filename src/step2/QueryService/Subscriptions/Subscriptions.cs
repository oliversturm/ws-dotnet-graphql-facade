using HotChocolate;
using HotChocolate.Types;
using QueryService.Data;

namespace QueryService.Subscriptions;

// [ExtendObjectType(OperationTypeNames.Subscription)]
// public class CustomerSubscriptions
// {
//     [Subscribe]
//     [Topic(SubscriptionTopics.CustomerChanged)]
//     public Customer CustomerChanged([EventMessage] Customer customer) => customer;
//
//     [Subscribe]
//     [Topic($"{SubscriptionTopics.CustomerChanged}:{{customerId}}")]
//     public Customer CustomerChangedById(int customerId, [EventMessage] Customer customer) =>
//         customer;
// }

