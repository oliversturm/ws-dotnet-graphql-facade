using Microsoft.EntityFrameworkCore;
//using QueryService.Data;
//using QueryService.Queries;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// builder.Services.AddPooledDbContextFactory<OriginalDatabaseContext>(options =>
//     options.UseSqlServer(connectionString)
// );

// Add GraphQL services
builder
    .Services.AddGraphQLServer()
    .AddQueryType()
    // Queries
    .AddTypeExtension<HelloWorldQueries>()
//     .AddTypeExtension<CustomerQueries>()
//     .AddTypeExtension<ProductQueries>()
//     .AddTypeExtension<OrderQueries>()
//     .AddTypeExtension<OrderLineQueries>()
//     .AddProjections()
//     .AddFiltering()
//     .AddSorting()
//    .RegisterDbContextFactory<OriginalDatabaseContext>();
;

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


[ExtendObjectType(OperationTypeNames.Query)]
public class HelloWorldQueries
{
    public int GetAnswer() => 42;
}
