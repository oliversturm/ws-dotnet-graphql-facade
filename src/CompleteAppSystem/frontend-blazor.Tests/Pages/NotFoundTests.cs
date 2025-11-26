using Bunit;
using Xunit;
using frontend_blazor.Pages;

namespace frontend_blazor.Tests.Pages;

public class NotFoundTests : TestContext
{
    [Fact]
    public void NotFound_RendersCorrectly()
    {
        // Arrange & Act
        var cut = RenderComponent<NotFound>();

        // Assert
        Assert.Contains("Not Found", cut.Markup);
    }

    [Fact]
    public void NotFound_DisplaysNotFoundMessage()
    {
        // Arrange & Act
        var cut = RenderComponent<NotFound>();

        // Assert
        var heading = cut.Find("h3");
        Assert.Equal("Not Found", heading.TextContent.Trim());
    }

    [Fact]
    public void NotFound_DisplaysApologyMessage()
    {
        // Arrange & Act
        var cut = RenderComponent<NotFound>();

        // Assert
        Assert.Contains("Sorry, the content you are looking for does not exist.", cut.Markup);
    }
}
