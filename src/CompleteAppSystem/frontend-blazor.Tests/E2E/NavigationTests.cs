using Microsoft.Playwright;
using Xunit;

namespace frontend_blazor.Tests.E2E;

public class NavigationTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private IPage _page = null!;

    private static string BaseUrl => Environment.GetEnvironmentVariable("BASE_URL") ?? "http://proxy";

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Headless = true
        });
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
    public async Task Should_Load_Blazor_Application()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor");

        // Should see the main heading
        await _page.WaitForSelectorAsync("h1:has-text('Order Management System')");

        // Should see Blazor edition badge
        await Assertions.Expect(_page.Locator("body")).ToContainTextAsync("Blazor");
    }

    [Fact]
    public async Task Should_Navigate_Between_Main_Sections()
    {
        await _page.GotoAsync($"{BaseUrl}/blazor");

        // Navigate to each main section
        var sections = new[]
        {
            new { Link = "customers", Heading = "Customers" },
            new { Link = "products", Heading = "Products" },
            new { Link = "orders", Heading = "Orders" }
        };

        foreach (var section in sections)
        {
            // Click navigation link using relative href (Blazor NavLink renders with relative hrefs)
            await _page.ClickAsync($"a[href='{section.Link}']");

            // Verify heading
            await _page.WaitForSelectorAsync($"h2:has-text('{section.Heading}')");

            // Should see a table (all sections use tables)
            await Assertions.Expect(_page.Locator("table")).ToBeVisibleAsync();
        }
    }

    [Fact]
    public async Task Should_Handle_Navigation_To_Home()
    {
        // Start at a different page
        await _page.GotoAsync($"{BaseUrl}/blazor/customers");

        // Click home/logo link (Blazor NavLink renders with empty string for home)
        await _page.ClickAsync("a:has-text('Home')");

        // Should see home page
        await _page.WaitForSelectorAsync("h1:has-text('Order Management System')");
        await Assertions.Expect(_page.Locator("body")).ToContainTextAsync("Blazor WebAssembly Edition");
    }
}
