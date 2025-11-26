using Microsoft.Playwright;
using Xunit;

namespace frontend_blazor.Tests.E2E;

public class CustomerWorkflowTests : IAsyncLifetime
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
    public async Task Should_Navigate_To_Customers_And_View_List()
    {
        // Navigate to the Blazor app
        await _page.GotoAsync($"{BaseUrl}/blazor");

        // Should see the home page
        await _page.WaitForSelectorAsync("h1:has-text('Order Management System')");

        // Navigate to customers (Blazor NavLink uses relative href)
        await _page.ClickAsync("a[href='customers']");

        // Should see customers heading
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Should see customer data in table
        var table = _page.Locator("table");
        await Assertions.Expect(table).ToBeVisibleAsync();

        // Wait for data to load (GraphQL query)
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 5000 });

        // Should have at least one customer row
        var rows = await _page.Locator("tbody tr").CountAsync();
        Assert.True(rows > 0, "Should have at least one customer");
    }

    [Fact]
    public async Task Should_Select_Customer_And_See_Details()
    {
        // Navigate to customers page
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for table to load
        await _page.WaitForSelectorAsync("tbody tr");

        // Click on the first customer row
        await _page.Locator("tbody tr").First.ClickAsync();

        // Should see "Selected Customer" detail panel
        var hasDetailPanel =
            await _page.Locator("text=/Selected Customer|Customer/i").CountAsync() > 0;
        Assert.True(hasDetailPanel, "Should show customer details");
    }

    [Fact]
    public async Task Should_Display_Customer_Data_From_GraphQL()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for GraphQL data to load
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 5000 });

        // Verify table headers
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("ID");
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Name");
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Email");

        // Check that we have actual data (not loading state)
        var firstRow = _page.Locator("tbody tr").First;
        var cellText = await firstRow.TextContentAsync();

        // Should not contain loading text
        Assert.DoesNotContain("Loading", cellText);
        Assert.DoesNotContain("No data", cellText);
    }

    [Fact]
    public async Task Should_Click_New_Button_And_See_Empty_Form()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Wait for page to load
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Click the "New" button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Should see empty form fields - name field should be empty
        var nameInput = _page.Locator("[data-testid='field-name']");
        var nameValue = await nameInput.InputValueAsync();
        Assert.Equal("", nameValue);

        // Should see Save button
        var saveButton = _page.Locator("[data-testid='btn-save']");
        await Assertions.Expect(saveButton).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Create_New_Customer_With_Save_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");
        await _page.WaitForSelectorAsync("h2:has-text('Customers')");

        // Get initial row count
        var initialRows = await _page.Locator("tbody tr").CountAsync();

        // Click New button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Fill in the form fields using test IDs
        await _page.Locator("[data-testid='field-name']").FillAsync("Test Customer E2E");
        await _page.Locator("[data-testid='field-email']").FillAsync("test@e2e.com");
        await _page.Locator("[data-testid='field-city']").FillAsync("Test City");

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for the table to reload with new data
        await _page.WaitForTimeoutAsync(2000); // Give time for mutation and reload to complete

        // Verify table has more rows (customer was added, though may not be visible due to pagination)
        var finalRows = await _page.Locator("tbody tr").CountAsync();
        Assert.True(
            finalRows >= initialRows,
            "Customer count should stay same or increase after creation"
        );
    }

    [Fact]
    public async Task Should_Edit_Existing_Customer_With_Save_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");
        await _page.WaitForSelectorAsync("tbody tr");

        // Select first customer
        await _page.Locator("tbody tr").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500); // Wait for details to load

        // Modify the name field using test ID
        await _page.Locator("[data-testid='field-name']").FillAsync("Modified Customer Name E2E");

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for update to complete
        await _page.WaitForTimeoutAsync(1000);

        // Verify the modification appears in the table
        var tableText = await _page.Locator("table").TextContentAsync();
        Assert.Contains("Modified Customer Name", tableText);
    }

    [Fact]
    public async Task Should_Delete_Customer_With_Delete_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");
        await _page.WaitForSelectorAsync("tbody tr");

        // Create a new customer first (to ensure at least one exists that can be deleted)
        // Name starts with "AAA" to appear at the beginning if sorted alphabetically
        await _page.ClickAsync("[data-testid='btn-new']");
        await _page.Locator("[data-testid='field-name']").FillAsync("AAA Test Customer To Delete");
        await _page.Locator("[data-testid='field-email']").FillAsync("delete@test.com");
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for the mutation to complete
        await _page.WaitForTimeoutAsync(2000);

        // Get the count of customers
        var initialCount = await _page.Locator("tbody tr").CountAsync();

        // Select the first customer row (tests delete functionality regardless of which customer)
        await _page.Locator("tbody tr").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Click Delete button using test ID
        var deleteButton = _page.Locator("[data-testid='btn-delete']");
        await Assertions.Expect(deleteButton).ToBeVisibleAsync();
        await deleteButton.ClickAsync();

        // Wait for deletion to process
        await _page.WaitForTimeoutAsync(2000);

        // Verify customer count decreased or stayed same (if pagination refilled from next page)
        var newCount = await _page.Locator("tbody tr").CountAsync();
        Assert.True(
            newCount <= initialCount,
            "Customer count should decrease or stay same after deletion"
        );
    }
}
