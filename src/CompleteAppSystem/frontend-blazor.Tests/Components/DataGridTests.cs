using Bunit;
using frontend_blazor.Components;
using frontend_blazor.Models;
using Xunit;

namespace frontend_blazor.Tests.Components;

public class DataGridTests : TestContext
{
    [Fact]
    public void DataGrid_ShowsLoadingState_WhenLoadingIsTrue()
    {
        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Loading, true)
            .Add(p => p.LoadingMessage, "Loading data...")
            .Add(p => p.Columns, new List<ColumnConfig>())
            .Add(p => p.Data, new List<GridTestEntity>())
        );

        Assert.Contains("Loading data...", cut.Markup);
        Assert.DoesNotContain("<table", cut.Markup);
    }

    [Fact]
    public void DataGrid_ShowsEmptyState_WhenNoData()
    {
        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Loading, false)
            .Add(p => p.EmptyMessage, "No records found")
            .Add(p => p.Columns, new List<ColumnConfig>())
            .Add(p => p.Data, new List<GridTestEntity>())
        );

        Assert.Contains("No records found", cut.Markup);
        Assert.DoesNotContain("<table", cut.Markup);
    }

    [Fact]
    public void DataGrid_RendersTable_WhenDataProvided()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
            new ColumnConfig { Key = "Name", Label = "Name" },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1, Name = "Item 1" },
            new GridTestEntity { Id = 2, Name = "Item 2" },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
            .Add(p => p.Loading, false)
        );

        Assert.Contains("<table", cut.Markup);
        Assert.Contains("ID", cut.Markup);
        Assert.Contains("Name", cut.Markup);
        Assert.Contains("Item 1", cut.Markup);
        Assert.Contains("Item 2", cut.Markup);
    }

    [Fact]
    public void DataGrid_RendersColumnHeaders_Correctly()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
            new ColumnConfig { Key = "Name", Label = "Full Name" },
            new ColumnConfig { Key = "Email", Label = "Email Address" },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1, Name = "Test", Email = "test@example.com" },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
        );

        Assert.Contains("ID", cut.Markup);
        Assert.Contains("Full Name", cut.Markup);
        Assert.Contains("Email Address", cut.Markup);
    }

    [Fact]
    public void DataGrid_RendersMultipleRows_Correctly()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
            new ColumnConfig { Key = "Name", Label = "Name" },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1, Name = "First" },
            new GridTestEntity { Id = 2, Name = "Second" },
            new GridTestEntity { Id = 3, Name = "Third" },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
        );

        // Check all rows are rendered
        Assert.Contains("First", cut.Markup);
        Assert.Contains("Second", cut.Markup);
        Assert.Contains("Third", cut.Markup);

        // Count table rows (should be 3 data rows)
        var rows = cut.FindAll("tbody tr");
        Assert.Equal(3, rows.Count);
    }

    [Fact]
    public void DataGrid_AppliesSelectedRowStyling_WhenRowIsSelected()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
            new ColumnConfig { Key = "Name", Label = "Name" },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1, Name = "First" },
            new GridTestEntity { Id = 2, Name = "Second" },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
            .Add(p => p.SelectedId, 1) // Select first row
        );

        // Selected row should have blue background
        Assert.Contains("bg-blue-50", cut.Markup);
    }

    [Fact]
    public void DataGrid_RendersCustomRendererOutput()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
            new ColumnConfig
            {
                Key = "Price",
                Label = "Price",
                Render = (val) => $"${Convert.ToDecimal(val):F2}"
            },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1, Price = 99.99m },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
        );

        // Custom renderer should format price
        Assert.Contains("$99.99", cut.Markup);
    }

    [Fact]
    public void DataGrid_HasClickableCursor_OnRows()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1 },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
        );

        // Rows should have cursor-pointer class
        Assert.Contains("cursor-pointer", cut.Markup);
    }

    [Fact]
    public void DataGrid_HasHoverEffect_OnRows()
    {
        var columns = new List<ColumnConfig>
        {
            new ColumnConfig { Key = "Id", Label = "ID" },
        };

        var data = new List<GridTestEntity>
        {
            new GridTestEntity { Id = 1 },
        };

        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Columns, columns)
            .Add(p => p.Data, data)
        );

        // Rows should have hover effect
        Assert.Contains("hover:bg-gray-50", cut.Markup);
    }

    [Fact]
    public void DataGrid_UsesCustomMessages()
    {
        var cut = RenderComponent<DataGrid<GridTestEntity>>(parameters => parameters
            .Add(p => p.Loading, true)
            .Add(p => p.LoadingMessage, "Please wait...")
            .Add(p => p.Columns, new List<ColumnConfig>())
            .Add(p => p.Data, new List<GridTestEntity>())
        );

        Assert.Contains("Please wait...", cut.Markup);

        cut.SetParametersAndRender(parameters => parameters
            .Add(p => p.Loading, false)
            .Add(p => p.EmptyMessage, "Nothing here")
            .Add(p => p.Data, new List<GridTestEntity>())
        );

        Assert.Contains("Nothing here", cut.Markup);
    }
}

// Test entity for DataGrid tests
public class GridTestEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
