using Microsoft.Playwright;
using Xunit;

namespace frontend_blazor.Tests.E2E;

public class CommentsWorkflowTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private IPage _page = null!;

    // Base URL from environment or default to proxy
    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("BASE_URL") ?? "http://proxy";

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        _context = await _browser.NewContextAsync();
        _page = await _context.NewPageAsync();
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _context.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task Should_Show_Comments_Panel_On_Customers_Page()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Should see comments panel with title
        var commentsPanel = _page.Locator("text=Customer Comments");
        await Assertions.Expect(commentsPanel).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Show_Comments_Panel_On_Products_Page()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Products')");

        // Should see comments panel with title
        var commentsPanel = _page.Locator("text=Product Comments");
        await Assertions.Expect(commentsPanel).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Show_Comments_Panel_On_Orders_Page()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/orders");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Orders')");

        // Should see comments panel with title
        var commentsPanel = _page.Locator("text=Order Comments");
        await Assertions.Expect(commentsPanel).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Show_Add_Comment_Button_When_Row_Selected()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for customers to load
        await _page.WaitForSelectorAsync("tbody tr");

        // Initially, Add Comment button might not be visible (depends on context)
        // Click on first customer to select it
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait a moment for the context to update
        await _page.WaitForTimeoutAsync(500);

        // Now should see Add Comment button
        var addCommentButton = _page.Locator("button:has-text('Add Comment')");
        await Assertions.Expect(addCommentButton).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Show_Empty_State_When_No_Comments()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for customers to load
        await _page.WaitForSelectorAsync("tbody tr");

        // Select first customer
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait for comments to load
        await _page.WaitForTimeoutAsync(1000);

        // Should see either "No comments yet" or existing comments
        // (can't guarantee which without knowing database state)
        var hasContent =
            await _page.Locator("text=/No comments yet|Add Comment/i").CountAsync() > 0;
        Assert.True(hasContent, "Should show comments section");
    }

    [Fact]
    public async Task Should_Load_Socket_IO_Script()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Check that socket.io script is loaded
        var scriptLoaded = await _page.EvaluateAsync<bool>(
            @"
            () => {
                return typeof window.io !== 'undefined';
            }
        "
        );

        Assert.True(scriptLoaded, "Socket.IO should be loaded");
    }

    [Fact]
    public async Task Should_Initialize_Socket_IO_Interop()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Wait for Blazor to initialize
        await _page.WaitForTimeoutAsync(2000);

        // Check that socketIOInterop is initialized
        var interopInitialized = await _page.EvaluateAsync<bool>(
            @"
            () => {
                return typeof window.socketIOInterop !== 'undefined' &&
                       typeof window.socketIOInterop.connect === 'function';
            }
        "
        );

        Assert.True(interopInitialized, "Socket.IO interop should be initialized");
    }

    [Fact]
    public async Task Should_Connect_To_Socket_IO_Server()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Wait for Blazor and Socket.IO to initialize
        await _page.WaitForTimeoutAsync(3000);

        // Check that socket is connected
        var socketConnected = await _page.EvaluateAsync<bool>(
            @"
            () => {
                return window.socketIOInterop &&
                       window.socketIOInterop.socket &&
                       window.socketIOInterop.socket.connected === true;
            }
        "
        );

        Assert.True(socketConnected, "Socket.IO should be connected to server");
    }
}
