using Microsoft.EntityFrameworkCore;
using QueryService.Data;
using QueryService.Mutations;
using QueryService.Queries;
// using QueryService.Resolvers;
// using QueryService.Services;
// using QueryService.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddPooledDbContextFactory<OriginalDatabaseContext>(options =>
    options.UseSqlServer(connectionString)
);

// Add GraphQL services
builder
    .Services.AddGraphQLServer()
    .AddQueryType()
    // .AddMutationType()
    // .AddSubscriptionType()
    // Queries
    .AddTypeExtension<CustomerQueries>()
    .AddTypeExtension<ProductQueries>()
    .AddTypeExtension<OrderQueries>()
    .AddTypeExtension<OrderLineQueries>()
    // Mutations
    // .AddTypeExtension<CustomerMutations>()
    // .AddTypeExtension<ProductMutations>()
    // .AddTypeExtension<OrderMutations>()
    // .AddTypeExtension<OrderLineMutations>()
    // Subscriptions
    // .AddTypeExtension<CustomerSubscriptions>()
    // .AddTypeExtension<ProductSubscriptions>()
    // .AddTypeExtension<OrderSubscriptions>()
    // .AddTypeExtension<OrderLineSubscriptions>()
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
