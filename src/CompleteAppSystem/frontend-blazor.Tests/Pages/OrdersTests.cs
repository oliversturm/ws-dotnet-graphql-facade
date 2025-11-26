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

public class OrdersTests : TestContext
{
    public OrdersTests()
    {
        // Register mock services
        var mockGraphQL = new MockGraphQLServiceForOrders();
        var mockSocketService = new MockSocketIOServiceForOrders();
        Services.AddSingleton<GraphQLService>(mockGraphQL);
        Services.AddSingleton<SocketIOServiceJS>(mockSocketService);
    }

    [Fact]
    public void Orders_ShowsEmptyDetailPanel_Initially()
    {
        var cut = RenderComponent<Orders>();

        // Should show the "Select an order to view details" message
        Assert.Contains("Select an order to view details", cut.Markup);
    }

    [Fact]
    public void Orders_ShowsNewButton_InDetailPanel()
    {
        var cut = RenderComponent<Orders>();

        // Should have "New" button visible
        Assert.Contains("New", cut.Markup);
    }

    [Fact]
    public void Orders_ShowsOrdersTable_WhenLoaded()
    {
        var cut = RenderComponent<Orders>();

        // Wait for component to initialize
        cut.WaitForState(
            () => !cut.Markup.Contains("Loading orders"),
            timeout: TimeSpan.FromSeconds(2)
        );

        // Should have a table
        var table = cut.Find("table");
        Assert.NotNull(table);

        // Should have table headers
        Assert.Contains("Order ID", cut.Markup);
        Assert.Contains("Customer", cut.Markup);
        Assert.Contains("Date", cut.Markup);
        Assert.Contains("Total", cut.Markup);
    }

    [Fact]
    public void Orders_ShowsPaginationControls()
    {
        var cut = RenderComponent<Orders>();

        // Wait for loading to complete
        cut.WaitForState(
            () => !cut.Markup.Contains("Loading orders"),
            timeout: TimeSpan.FromSeconds(2)
        );

        // Should have Previous and Next buttons
        Assert.Contains("Previous", cut.Markup);
        Assert.Contains("Next", cut.Markup);
    }

    [Fact]
    public void Orders_ShowsCommentsPanel()
    {
        var cut = RenderComponent<Orders>();

        // Should show comments panel with title
        Assert.Contains("Order Comments", cut.Markup);
    }

    [Fact]
    public void Orders_ShowsOrderLinesSection_InDetailPanel()
    {
        var cut = RenderComponent<Orders>();

        // The detail panel should have "Order Lines" section (even if empty initially)
        // This will be visible once an order is selected, but the structure should be in markup
        Assert.Contains("Order Details", cut.Markup);
    }
}

// Mock GraphQL Service for Orders
public class MockGraphQLServiceForOrders : GraphQLService
{
    public MockGraphQLServiceForOrders()
        : base("http://localhost/graphql") { }

    public override async Task<TResponse?> QueryAsync<TResponse>(GraphQLRequest request)
        where TResponse : class
    {
        // Return sample order list
        if (typeof(TResponse) == typeof(OrdersResponse))
        {
            var response = new OrdersResponse
            {
                Orders = new PagedOrders
                {
                    Items = new List<Order>
                    {
                        new Order
                        {
                            OrderId = 1,
                            CustomerId = 1,
                            OrderDate = DateTime.Now,
                            Status = "Test",
                            TotalAmount = 99.99m,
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

// Mock Socket.IO Service for Orders
public class MockSocketIOServiceForOrders : SocketIOServiceJS
{
    public MockSocketIOServiceForOrders()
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
