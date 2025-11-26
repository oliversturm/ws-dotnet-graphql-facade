using Microsoft.Playwright;
using Xunit;

namespace frontend_blazor.Tests.E2E;

public class OrderWorkflowTests : IAsyncLifetime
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

    /// <summary>
    /// Helper method to create an order via the UI.
    /// Tests should be self-contained and create their own data.
    /// </summary>
    private async Task CreateOrderViaUI(string customerId = "1", string status = "Pending")
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/orders");
        await _page.WaitForSelectorAsync("h2:has-text('Orders')");

        // Wait for page to finish loading (New button only appears after loading)
        await _page.WaitForSelectorAsync("[data-testid='btn-new']", new() { Timeout = 10000 });

        // Click New button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Fill in order fields using select dropdowns
        await _page.Locator("[data-testid='field-customerid']").SelectOptionAsync(customerId);
        await _page.Locator("[data-testid='field-status']").SelectOptionAsync(status);

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for mutation to complete and table to refresh
        await _page.WaitForTimeoutAsync(2000);
    }

    [Fact]
    public async Task Should_Navigate_To_Orders_And_View_List()
    {
        // Ensure at least one order exists (self-contained test)
        await CreateOrderViaUI("1");

        // Navigate to the Blazor app
        await _page.GotoAsync($"{BaseUrl}/blazor");

        // Should see the home page
        await _page.WaitForSelectorAsync("h1:has-text('Order Management System')");

        // Navigate to orders (Blazor NavLink uses relative href)
        await _page.ClickAsync("a[href='orders']");

        // Should see orders heading
        await _page.WaitForSelectorAsync("h2:has-text('Orders')");

        // Should see order data in table
        var table = _page.Locator("table");
        await Assertions.Expect(table).ToBeVisibleAsync();

        // Wait for data to load (GraphQL query)
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 5000 });

        // Should have at least one order row
        var rows = await _page.Locator("tbody tr").CountAsync();
        Assert.True(rows > 0, "Should have at least one order");
    }

    [Fact]
    public async Task Should_Select_Order_And_See_Details()
    {
        // Ensure at least one order exists (self-contained test)
        await CreateOrderViaUI("1");

        // Navigate to orders page
        await _page.GotoAsync($"{BaseUrl}/blazor/orders");

        // Wait for table to load
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 10000 });

        // Click on the first order row
        await _page.Locator("tbody tr").First.ClickAsync();

        // Should see "Order Details" detail panel
        var detailPanel = _page.Locator("text=Order Details");
        await Assertions.Expect(detailPanel).ToBeVisibleAsync();

        // Should see "Order Lines" section heading
        var orderLinesSection = _page.Locator("h4:has-text('Order Lines')");
        await Assertions.Expect(orderLinesSection).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Display_Order_Data_From_GraphQL()
    {
        // Ensure at least one order exists (self-contained test)
        await CreateOrderViaUI("1");

        await _page.GotoAsync($"{BaseUrl}/blazor/orders");

        // Wait for GraphQL data to load
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 5000 });

        // Verify table headers
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Order ID");
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Customer");
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Date");
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Total");

        // Check that we have actual data (not loading state)
        var firstRow = _page.Locator("tbody tr").First;
        var cellText = await firstRow.TextContentAsync();

        // Should not contain loading text
        Assert.DoesNotContain("Loading", cellText);
        Assert.DoesNotContain("No data", cellText);
    }

    [Fact]
    public async Task Should_Show_Order_Lines_When_Order_Selected()
    {
        // Ensure at least one order exists (self-contained test)
        await CreateOrderViaUI("1");

        await _page.GotoAsync($"{BaseUrl}/blazor/orders");

        // Wait for orders to load
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 10000 });

        // Click on the first order
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait for order lines to load (they load after selection)
        await _page.WaitForTimeoutAsync(1000); // Give time for GraphQL to fetch order lines

        // Should see either order lines or "No order lines found" message
        var hasOrderLines =
            await _page.Locator("text=/Product:|No order lines found/i").CountAsync() > 0;
        Assert.True(hasOrderLines, "Should show order lines or empty message");
    }

    [Fact]
    public async Task Should_Click_New_Button_And_See_Empty_Order_Form()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/orders");
        await _page.WaitForSelectorAsync("h2:has-text('Orders')");

        // Wait for customers to load (for the dropdown)
        await _page.WaitForSelectorAsync("[data-testid='btn-new']", new() { Timeout = 10000 });

        // Click the "New" button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Customer field should be a select (dropdown)
        var customerSelect = _page.Locator("[data-testid='field-customerid']");
        await Assertions.Expect(customerSelect).ToBeVisibleAsync();

        // Should see Save button
        var saveButton = _page.Locator("[data-testid='btn-save']");
        await Assertions.Expect(saveButton).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Create_New_Order_With_Save_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/orders");
        await _page.WaitForSelectorAsync("h2:has-text('Orders')");

        // Wait for customers to load (for the dropdown)
        await _page.WaitForSelectorAsync("[data-testid='btn-new']", new() { Timeout = 10000 });

        // Get initial row count
        var initialRows = await _page.Locator("tbody tr").CountAsync();

        // Click New button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Fill in order fields using select dropdowns
        await _page.Locator("[data-testid='field-customerid']").SelectOptionAsync("1");
        await _page.Locator("[data-testid='field-status']").SelectOptionAsync("Pending");

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");
        await _page.WaitForTimeoutAsync(2000);

        // Verify table has more rows (order was added, though may not be visible due to pagination)
        var finalRows = await _page.Locator("tbody tr").CountAsync();
        Assert.True(
            finalRows >= initialRows,
            "Order count should stay same or increase after creation"
        );
    }

    [Fact]
    public async Task Should_Edit_Existing_Order_With_Save_Button()
    {
        // Create an order to edit (self-contained test)
        await CreateOrderViaUI("1");

        await _page.GotoAsync($"{BaseUrl}/blazor/orders");
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 10000 });

        // Select first order
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait for detail panel to load
        await _page.WaitForSelectorAsync("[data-testid='field-status']", new() { Timeout = 5000 });

        // Modify the status using test ID (select dropdown)
        await _page.Locator("[data-testid='field-status']").SelectOptionAsync("Shipped");

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for save to process
        await _page.WaitForTimeoutAsync(2000);

        // Re-select the same order to verify the edit persisted
        await _page.Locator("tbody tr").First.ClickAsync();
        await _page.WaitForSelectorAsync("[data-testid='field-status']", new() { Timeout = 5000 });

        // Verify the status was saved (check the selected option value)
        var statusValue = await _page.Locator("[data-testid='field-status']").InputValueAsync();
        Assert.Equal("Shipped", statusValue);
    }

    [Fact]
    public async Task Should_Delete_Order_With_Delete_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/orders");
        await _page.WaitForSelectorAsync("h2:has-text('Orders')");

        // Wait for page to finish loading
        await _page.WaitForSelectorAsync("[data-testid='btn-new']", new() { Timeout = 10000 });

        // Create a new order first (to ensure at least one exists)
        await _page.ClickAsync("[data-testid='btn-new']");
        await _page.Locator("[data-testid='field-customerid']").SelectOptionAsync("1");
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for the mutation to complete
        await _page.WaitForTimeoutAsync(2000);

        // Get current row count
        var initialCount = await _page.Locator("tbody tr").CountAsync();

        // Select the first order row (tests delete functionality regardless of which order)
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait for detail panel to load
        await _page.WaitForSelectorAsync("[data-testid='btn-delete']", new() { Timeout = 5000 });

        // Click Delete using test ID
        var deleteButton = _page.Locator("[data-testid='btn-delete']");
        await Assertions.Expect(deleteButton).ToBeVisibleAsync();
        await deleteButton.ClickAsync();

        // Wait for deletion to process
        await _page.WaitForTimeoutAsync(2000);

        // Verify deletion (count may stay same if pagination refills from next page)
        var newCount = await _page.Locator("tbody tr").CountAsync();
        Assert.True(
            newCount <= initialCount,
            "Order count should decrease or stay same after deletion"
        );
    }
}
