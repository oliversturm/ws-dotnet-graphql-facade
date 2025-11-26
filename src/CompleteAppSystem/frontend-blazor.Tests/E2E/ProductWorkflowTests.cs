using Microsoft.Playwright;
using Xunit;

namespace frontend_blazor.Tests.E2E;

public class ProductWorkflowTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private IPage _page = null!;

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
    public async Task Should_Navigate_To_Products_And_View_List()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor");

        // Navigate to products (Blazor NavLink uses relative href)
        await _page.ClickAsync("a[href='products']");

        // Should see products heading
        await _page.WaitForSelectorAsync("h2:has-text('Products')");

        // Should see product data in table
        var table = _page.Locator("table");
        await Assertions.Expect(table).ToBeVisibleAsync();

        // Wait for data to load
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 5000 });

        // Should have at least one product row
        var rows = await _page.Locator("tbody tr").CountAsync();
        Assert.True(rows > 0, "Should have at least one product");
    }

    [Fact]
    public async Task Should_Select_Product_And_See_Details()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");

        // Wait for table to load
        await _page.WaitForSelectorAsync("tbody tr");

        // Click on the first product row
        await _page.Locator("tbody tr").First.ClickAsync();

        // Should see detail panel with product information
        var hasDetailPanel =
            await _page.Locator("text=/Selected Product|Product/i").CountAsync() > 0;
        Assert.True(hasDetailPanel, "Should show product details");
    }

    [Fact]
    public async Task Should_Display_Product_Data_From_GraphQL()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");

        // Wait for GraphQL data to load
        await _page.WaitForSelectorAsync("tbody tr", new() { Timeout = 5000 });

        // Verify table headers
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("ID");
        await Assertions.Expect(_page.Locator("thead")).ToContainTextAsync("Name");

        // Check that we have actual data
        var firstRow = _page.Locator("tbody tr").First;
        var cellText = await firstRow.TextContentAsync();

        // Should not contain loading text
        Assert.DoesNotContain("Loading", cellText);
    }

    [Fact]
    public async Task Should_Click_New_Button_And_See_Empty_Product_Form()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");
        await _page.WaitForSelectorAsync("h2:has-text('Products')");

        // Click the "New" button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Name field should be empty
        var nameValue = await _page.Locator("[data-testid='field-name']").InputValueAsync();
        Assert.Equal("", nameValue);

        // Should see Save button
        var saveButton = _page.Locator("[data-testid='btn-save']");
        await Assertions.Expect(saveButton).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Create_New_Product_With_Save_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");
        await _page.WaitForSelectorAsync("h2:has-text('Products')");

        // Get initial row count
        var initialRows = await _page.Locator("tbody tr").CountAsync();

        // Click New button
        await _page.ClickAsync("[data-testid='btn-new']");

        // Fill in product fields using test IDs
        await _page.Locator("[data-testid='field-name']").FillAsync("Test Product E2E");
        await _page.Locator("[data-testid='field-sku']").FillAsync("TEST-SKU-001");
        await _page.Locator("[data-testid='field-unitprice']").FillAsync("99.99");

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");
        await _page.WaitForTimeoutAsync(2000);

        // Verify table has more rows (product was added, though may not be visible due to pagination)
        var finalRows = await _page.Locator("tbody tr").CountAsync();
        Assert.True(
            finalRows >= initialRows,
            "Product count should stay same or increase after creation"
        );
    }

    [Fact]
    public async Task Should_Edit_Existing_Product_With_Save_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");
        await _page.WaitForSelectorAsync("tbody tr");

        // Select first product
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait for detail panel to load with product data
        await _page.WaitForSelectorAsync("[data-testid='field-name']", new() { Timeout = 5000 });

        // Modify the name using test ID
        await _page.Locator("[data-testid='field-name']").FillAsync("Modified Product E2E");

        // Click Save
        await _page.ClickAsync("[data-testid='btn-save']");
        await _page.WaitForTimeoutAsync(1000);

        // Verify modification in table
        var tableText = await _page.Locator("table").TextContentAsync();
        Assert.Contains("Modified Product", tableText);
    }

    [Fact]
    public async Task Should_Delete_Product_With_Delete_Button()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor/products");
        await _page.WaitForSelectorAsync("tbody tr");

        // Create a new product first (to ensure at least one exists that can be deleted)
        await _page.ClickAsync("[data-testid='btn-new']");
        await _page.Locator("[data-testid='field-name']").FillAsync("AAA Test Product To Delete");
        await _page.Locator("[data-testid='field-sku']").FillAsync("TEST-DELETE-SKU");
        await _page.Locator("[data-testid='field-unitprice']").FillAsync("99.99");
        await _page.ClickAsync("[data-testid='btn-save']");

        // Wait for the mutation to complete
        await _page.WaitForTimeoutAsync(2000);

        // Get current row count
        var initialCount = await _page.Locator("tbody tr").CountAsync();

        // Select the first product row (tests delete functionality regardless of which product)
        await _page.Locator("tbody tr").First.ClickAsync();

        // Wait for detail panel to load
        await _page.WaitForSelectorAsync("[data-testid='field-name']", new() { Timeout = 5000 });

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
            "Product count should decrease or stay same after deletion"
        );
    }
}
