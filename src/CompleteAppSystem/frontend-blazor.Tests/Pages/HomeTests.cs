using Bunit;
using Xunit;
using frontend_blazor.Pages;

namespace frontend_blazor.Tests.Pages;

public class HomeTests : TestContext
{
    [Fact]
    public void Home_RendersCorrectly()
    {
        // Arrange & Act
        var cut = RenderComponent<Home>();

        // Assert
        cut.MarkupMatches(@"
            <div class=""px-4 py-6 sm:px-0"">
                <div class=""text-center"">
                    <h1 class=""text-3xl font-bold text-gray-900"">
                        Order Management System
                    </h1>
                    <p class=""mt-2 text-gray-600"">
                        Select a section from the menu above
                    </p>
                    <p class=""mt-4 text-sm text-purple-600 font-medium"">
                        Blazor WebAssembly Edition
                    </p>
                </div>
            </div>
        ");
    }

    [Fact]
    public void Home_DisplaysCorrectPageTitle()
    {
        // Arrange & Act
        var cut = RenderComponent<Home>();

        // Assert
        Assert.Contains("Order Management System", cut.Markup);
    }

    [Fact]
    public void Home_DisplaysBlazorEditionBadge()
    {
        // Arrange & Act
        var cut = RenderComponent<Home>();

        // Assert
        var badge = cut.Find("p.text-purple-600");
        Assert.Equal("Blazor WebAssembly Edition", badge.TextContent.Trim());
    }

    [Fact]
    public void Home_HasCenteredLayout()
    {
        // Arrange & Act
        var cut = RenderComponent<Home>();

        // Assert
        var centerDiv = cut.Find("div.text-center");
        Assert.NotNull(centerDiv);
    }
}
