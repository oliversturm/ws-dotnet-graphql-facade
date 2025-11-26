using Bunit;
using frontend_blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace frontend_blazor.Tests.Components;

public class PaginationTests : TestContext
{
    [Fact]
    public void Pagination_DoesNotRender_WhenOnlyOnePage()
    {
        // Arrange & Act
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 0)
            .Add(p => p.TotalCount, 5)
            .Add(p => p.PageSize, 10)
        );

        // Assert - Should render nothing when total pages <= 1
        Assert.Empty(cut.Markup);
    }

    [Fact]
    public void Pagination_Renders_WhenMultiplePages()
    {
        // Arrange & Act
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 0)
            .Add(p => p.TotalCount, 25)
            .Add(p => p.PageSize, 10)
        );

        // Assert
        Assert.Contains("Showing page", cut.Markup);
        Assert.Contains("Previous", cut.Markup);
        Assert.Contains("Next", cut.Markup);
    }

    [Fact]
    public void Pagination_ShowsCorrectPageNumbers()
    {
        // Arrange & Act
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 1)
            .Add(p => p.TotalCount, 30)
            .Add(p => p.PageSize, 10)
        );

        // Assert - Should show "Showing page 2 of 3"
        Assert.Contains("Showing page", cut.Markup);
        Assert.Contains("2", cut.Markup); // Current page (0-indexed + 1)
        Assert.Contains("3", cut.Markup); // Total pages
    }

    [Fact]
    public void Pagination_PreviousButton_DisabledOnFirstPage()
    {
        // Arrange & Act
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 0)
            .Add(p => p.TotalCount, 20)
            .Add(p => p.PageSize, 10)
        );

        // Assert
        var previousButtons = cut.FindAll("button:contains('Previous')");
        foreach (var button in previousButtons)
        {
            Assert.True(button.HasAttribute("disabled"));
        }
    }

    [Fact]
    public void Pagination_NextButton_DisabledOnLastPage()
    {
        // Arrange & Act
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 1) // Last page (0-indexed)
            .Add(p => p.TotalCount, 20)
            .Add(p => p.PageSize, 10)
        );

        // Assert
        var nextButtons = cut.FindAll("button:contains('Next')");
        foreach (var button in nextButtons)
        {
            Assert.True(button.HasAttribute("disabled"));
        }
    }

    [Fact]
    public async Task Pagination_PreviousButton_InvokesCallback()
    {
        // Arrange
        var newPage = -1;
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 1)
            .Add(p => p.TotalCount, 30)
            .Add(p => p.PageSize, 10)
            .Add(p => p.OnPageChange, EventCallback.Factory.Create<int>(this, (page) => { newPage = page; }))
        );

        // Act - Click first Previous button (mobile view)
        var previousButton = cut.FindAll("button:contains('Previous')")[0];
        await previousButton.ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());

        // Assert
        Assert.Equal(0, newPage); // Should go from page 1 to page 0
    }

    [Fact]
    public async Task Pagination_NextButton_InvokesCallback()
    {
        // Arrange
        var newPage = -1;
        var cut = RenderComponent<Pagination>(parameters => parameters
            .Add(p => p.CurrentPage, 0)
            .Add(p => p.TotalCount, 30)
            .Add(p => p.PageSize, 10)
            .Add(p => p.OnPageChange, EventCallback.Factory.Create<int>(this, (page) => { newPage = page; }))
        );

        // Act - Click first Next button (mobile view)
        var nextButton = cut.FindAll("button:contains('Next')")[0];
        await nextButton.ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());

        // Assert
        Assert.Equal(1, newPage); // Should go from page 0 to page 1
    }
}
