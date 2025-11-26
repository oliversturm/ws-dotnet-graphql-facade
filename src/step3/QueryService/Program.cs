using Microsoft.EntityFrameworkCore;
using QueryService.Data;
using QueryService.Mutations;
using QueryService.Queries;
using QueryService.Resolvers;
using QueryService.Services;
using QueryService.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddPooledDbContextFactory<OriginalDatabaseContext>(options =>
    options.UseSqlServer(connectionString)
);

// Add ArangoDB service
var arangoHost = builder.Configuration.GetValue<string>("ArangoDB:Host") ?? "arangodb";
var arangoUsername = builder.Configuration.GetValue<string>("ArangoDB:Username") ?? "root";
var arangoPassword =
    builder.Configuration.GetValue<string>("ArangoDB:Password") ?? "developer";

var arangoDbService = new ArangoDbService(arangoHost, arangoUsername, arangoPassword);
await arangoDbService.InitializeDatabaseAsync();
builder.Services.AddSingleton(arangoDbService);

// Add GraphQL services
builder
    .Services.AddGraphQLServer()
    .AddQueryType()
    .AddMutationType()
    .AddSubscriptionType()
    // Queries
    .AddTypeExtension<CustomerQueries>()
    .AddTypeExtension<ProductQueries>()
    .AddTypeExtension<OrderQueries>()
    .AddTypeExtension<OrderLineQueries>()
    .AddTypeExtension<SocialCommentQueries>()
    // Mutations
    .AddTypeExtension<CustomerMutations>()
    .AddTypeExtension<ProductMutations>()
    .AddTypeExtension<OrderMutations>()
    .AddTypeExtension<OrderLineMutations>()
    .AddTypeExtension<SocialCommentMutations>()
    // Subscriptions
    .AddTypeExtension<CustomerSubscriptions>()
    .AddTypeExtension<ProductSubscriptions>()
    .AddTypeExtension<OrderSubscriptions>()
    .AddTypeExtension<OrderLineSubscriptions>()
    // Field Resolvers
    .AddTypeExtension<CustomerFieldResolvers>()
    // Features
    .AddProjections()
    .AddFiltering()
    .AddSorting()
    .AddInMemorySubscriptions()
    .RegisterDbContextFactory<OriginalDatabaseContext>();

// Add CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();
app.UseWebSockets();
app.MapGraphQL();

app.Run();
