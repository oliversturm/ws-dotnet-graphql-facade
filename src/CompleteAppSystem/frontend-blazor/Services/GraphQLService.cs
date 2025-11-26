using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;

namespace frontend_blazor.Services;

public class GraphQLService
{
    private readonly GraphQLHttpClient _client;

    public GraphQLService(string graphQLEndpoint)
    {
        _client = new GraphQLHttpClient(graphQLEndpoint, new SystemTextJsonSerializer());
    }

    public virtual async Task<TResponse?> QueryAsync<TResponse>(GraphQLRequest request)
        where TResponse : class
    {
        var response = await _client.SendQueryAsync<TResponse>(request);
        return response.Data;
    }

    public virtual async Task<TResponse?> MutationAsync<TResponse>(GraphQLRequest request)
        where TResponse : class
    {
        var response = await _client.SendMutationAsync<TResponse>(request);
        return response.Data;
    }
}
