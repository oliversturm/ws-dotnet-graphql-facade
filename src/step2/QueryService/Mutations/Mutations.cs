using HotChocolate.Subscriptions;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using QueryService.Data;
using QueryService.InputTypes;
using QueryService.Subscriptions;

namespace QueryService.Mutations;

// [ExtendObjectType(OperationTypeNames.Mutation)]
// public class CustomerMutations
// {
//     // public async Task<MutationResult<Customer>> UpdateCustomerAsync(
//     //     OriginalDatabaseContext dbContext,
//     //     [Service] ITopicEventSender sender,
//     //     CustomerInput input
//     // )
//     // {
//     //     if (input.CustomerId == null)
//     //         return MutationResult<Customer>.NotFound();
//     //
//     //     var entity = await dbContext.Customers.FirstOrDefaultAsync(x =>
//     //         x.CustomerId == input.CustomerId
//     //     );
//     //     if (entity is null)
//     //         return MutationResult<Customer>.NotFound();
//     //
//     //     if (input.Name != null)
//     //         entity.Name = input.Name;
//     //     if (input.Email != null)
//     //         entity.Email = input.Email;
//     //     if (input.Phone != null)
//     //         entity.Phone = input.Phone;
//     //     if (input.Address != null)
//     //         entity.Address = input.Address;
//     //     if (input.City != null)
//     //         entity.City = input.City;
//     //     if (input.Country != null)
//     //         entity.Country = input.Country;
//     //
//     //     var errors = dbContext.CheckDbConstraints(entity);
//     //     if (errors != null)
//     //     {
//     //         return MutationResult<Customer>.Failure(errors);
//     //     }
//     //
//     //     await dbContext.SaveChangesAsync();
//     //     // await sender.SendAsync(SubscriptionTopics.CustomerChanged, entity);
//     //     // await sender.SendAsync($"{SubscriptionTopics.CustomerChanged}:{entity.CustomerId}", entity);
//     //
//     //     return MutationResult<Customer>.Success(entity);
//     // }
// }

