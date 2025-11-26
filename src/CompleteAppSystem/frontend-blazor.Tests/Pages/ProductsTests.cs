#nullable disable
using Bunit;
using frontend_blazor.Models;
using frontend_blazor.Pages;
using frontend_blazor.Services;
using GraphQL;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Xunit;

namespace frontend_blazor.Tests.Pages;

public class ProductsTests : TestContext
{
    public ProductsTests()
    {
        // Register mock services
        var mockGraphQL = new MockGraphQLService();
        var mockSocketService = new MockSocketIOServiceJS();
        Services.AddSingleton<GraphQLService>(mockGraphQL);
        Services.AddSingleton<SocketIOServiceJS>(mockSocketService);
    }

    [Fact]
    public void Products_ShowsEmptyDetailPanel_Initially()
    {
        var cut = RenderComponent<Products>();

        // Should show the "Select a product to view details" message
        Assert.Contains("Select a product to view details", cut.Markup);
    }

    [Fact]
    public void Products_ShowsNewButton_InDetailPanel()
    {
        var cut = RenderComponent<Products>();

        // Should have "New" button visible
        Assert.Contains("New", cut.Markup);
    }

    [Fact]
    public void Products_ShowsProductsTable_WhenLoaded()
    {
        var cut = RenderComponent<Products>();

        // Wait for component to initialize
        cut.WaitForState(
            () => !cut.Markup.Contains("Loading products"),
            timeout: TimeSpan.FromSeconds(2)
        );

        // Should have a table
        var table = cut.Find("table");
        Assert.NotNull(table);

        // Should have table headers
        Assert.Contains("ID", cut.Markup);
        Assert.Contains("Name", cut.Markup);
        Assert.Contains("SKU", cut.Markup);
        Assert.Contains("Price", cut.Markup);
        Assert.Contains("Stock", cut.Markup);
    }

    [Fact]
    public void Products_ShowsPaginationControls()
    {
        var cut = RenderComponent<Products>();

        // Wait for loading to complete
        cut.WaitForState(
            () => !cut.Markup.Contains("Loading products"),
            timeout: TimeSpan.FromSeconds(2)
        );

        // Should have Previous and Next buttons
        Assert.Contains("Previous", cut.Markup);
        Assert.Contains("Next", cut.Markup);
    }

    [Fact]
    public void Products_ShowsCommentsPanel()
    {
        var cut = RenderComponent<Products>();

        // Should show comments panel with title
        Assert.Contains("Product Comments", cut.Markup);
    }
}

// Mock GraphQL Service
public class MockGraphQLService : GraphQLService
{
    public MockGraphQLService()
        : base("http://localhost/graphql") { }

    public override async Task<TResponse?> QueryAsync<TResponse>(GraphQLRequest request)
        where TResponse : class
    {
        // Return sample product list
        if (typeof(TResponse) == typeof(ProductsResponse))
        {
            var response = new ProductsResponse
            {
                Products = new PagedProducts
                {
                    Items = new List<Product>
                    {
                        new Product
                        {
                            ProductId = 1,
                            Name = "Test Product",
                            Description = "Test Description",
                            Sku = "TEST-001",
                            UnitPrice = 99.99m,
                            StockQuantity = 10,
                            Category = "Test",
                            IsActive = true,
                        },
                    },
                    PageInfo = new PageInfo { HasNextPage = true },
                },
            };
            return await Task.FromResult(response as TResponse);
        }

        return await Task.FromResult<TResponse?>(default);
    }
}

// Mock Socket.IO Service (reusing from CommentsPanelTests)
public class MockSocketIOServiceJS : SocketIOServiceJS
{
    public MockSocketIOServiceJS()
        : base(null!, "http://localhost") { }

    public override Task<bool> ConnectAsync() => Task.FromResult(true);

    public override Task DisconnectAsync() => Task.CompletedTask;

    public override Task<List<SocialComment>> LoadCommentsAsync(string context) =>
        Task.FromResult(new List<SocialComment>());

    public override Task CreateCommentAsync(string context, string viewname, string comment) =>
        Task.CompletedTask;

    public override Task UpdateCommentAsync(string commentId, string comment) => Task.CompletedTask;

    public override Task NotifyEditingAsync(string context, string commentId, string comment) =>
        Task.CompletedTask;

    public override Task CancelEditingAsync(string context, string commentId) => Task.CompletedTask;

    public override Task RegisterEventHandlersAsync<T>(
        string context,
        DotNetObjectReference<T> componentReference
    )
        where T : class => Task.CompletedTask;

    public override Task UnregisterEventHandlersAsync(string context) => Task.CompletedTask;
}
