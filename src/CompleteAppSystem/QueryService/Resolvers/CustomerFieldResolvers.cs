using HotChocolate;
using HotChocolate.Types;
using QueryService.Data;
using QueryService.Services;

namespace QueryService.Resolvers;

/// <summary>
/// Field resolvers for the Customer type.
/// These resolvers extend Customer data with additional fields from other data sources.
/// </summary>
[ExtendObjectType(typeof(Customer))]
public class CustomerFieldResolvers
{
    /// <summary>
    /// Resolver for the socialComments field on Customer.
    /// This demonstrates the GraphQL facade pattern - extending SQL Server data
    /// with social comments from ArangoDB.
    ///
    /// This resolver is only executed when the client explicitly requests the
    /// socialComments field in their query, making it optional and efficient.
    /// </summary>
    public async Task<List<SocialComment>> GetSocialComments(
        [Parent] Customer customer,
        [Service] ArangoDbService arangoDb
    )
    {
        Console.WriteLine($"[GraphQL Field Resolver] GetSocialComments called for CustomerId={customer.CustomerId}");

        // Calculate the context for this customer
        // Using the same pattern as the frontend: "customer-{id}"
        var context = $"customer-{customer.CustomerId}";

        // Fetch comments from ArangoDB
        var comments = await arangoDb.GetCommentsByContextAsync(context);

        Console.WriteLine($"[GraphQL Field Resolver] Retrieved {comments.Count} comment(s) from ArangoDB for context={context}");

        return comments;
    }
}
