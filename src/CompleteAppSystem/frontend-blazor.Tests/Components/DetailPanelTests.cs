using Bunit;
using frontend_blazor.Components;
using frontend_blazor.Models;
using Xunit;

namespace frontend_blazor.Tests.Components;

public class DetailPanelTests : TestContext
{
    [Fact]
    public void DetailPanel_ShowsEmptyState_WhenDataIsNull()
    {
        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Title, "Test Details")
            .Add(p => p.SelectMessage, "Select a test to view details")
            .Add(p => p.Fields, new List<FieldConfig>())
            .Add(p => p.Data, null)
        );

        Assert.Contains("Test Details", cut.Markup);
        Assert.Contains("Select a test to view details", cut.Markup);
        Assert.Contains("New", cut.Markup);
        Assert.DoesNotContain("Save", cut.Markup);
        Assert.DoesNotContain("Delete", cut.Markup);
    }

    [Fact]
    public void DetailPanel_ShowsFilledState_WhenDataProvided()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Id", Label = "ID", ReadOnly = true },
            new FieldConfig { Key = "Name", Label = "Name" },
        };

        var data = new TestEntity { Id = 1, Name = "Test" };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Title, "Test Details")
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
            .Add(p => p.ShowDelete, false)
        );

        Assert.Contains("Test Details", cut.Markup);
        Assert.Contains("ID", cut.Markup);
        Assert.Contains("Name", cut.Markup);
        Assert.Contains("New", cut.Markup);
        Assert.Contains("Save", cut.Markup);
    }

    [Fact]
    public void DetailPanel_ShowsDeleteButton_WhenShowDeleteIsTrue()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Id", Label = "ID" },
        };

        var data = new TestEntity { Id = 1 };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
            .Add(p => p.ShowDelete, true)
        );

        Assert.Contains("Delete", cut.Markup);
    }

    [Fact]
    public void DetailPanel_DoesNotShowDeleteButton_WhenShowDeleteIsFalse()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Id", Label = "ID" },
        };

        var data = new TestEntity { Id = 1 };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
            .Add(p => p.ShowDelete, false)
        );

        Assert.DoesNotContain("Delete", cut.Markup);
    }

    [Fact]
    public void DetailPanel_RendersTextField_Correctly()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Name", Label = "Name", Type = "text" },
        };

        var data = new TestEntity { Name = "Test Name" };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
        );

        Assert.Contains("Name", cut.Markup);
        Assert.Contains("Test Name", cut.Markup);
        Assert.Contains("type=\"text\"", cut.Markup);
    }

    [Fact]
    public void DetailPanel_RendersTextareaField_Correctly()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Description", Label = "Description", Type = "textarea", Rows = 5 },
        };

        var data = new TestEntity { Description = "Test Description" };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
        );

        Assert.Contains("Description", cut.Markup);
        Assert.Contains("Test Description", cut.Markup);
        Assert.Contains("<textarea", cut.Markup);
        Assert.Contains("rows=\"5\"", cut.Markup);
    }

    [Fact]
    public void DetailPanel_RendersNumberField_Correctly()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Price", Label = "Price", Type = "number", Step = "0.01" },
        };

        var data = new TestEntity { Price = 99.99m };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
        );

        Assert.Contains("Price", cut.Markup);
        Assert.Contains("type=\"number\"", cut.Markup);
        Assert.Contains("step=\"0.01\"", cut.Markup);
    }

    [Fact]
    public void DetailPanel_RendersCheckboxField_Correctly()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "IsActive", Label = "Active", Type = "checkbox" },
        };

        var data = new TestEntity { IsActive = true };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
        );

        Assert.Contains("Active", cut.Markup);
        Assert.Contains("type=\"checkbox\"", cut.Markup);
    }

    [Fact]
    public void DetailPanel_RendersDateField_Correctly()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "CreatedDate", Label = "Created Date", Type = "date" },
        };

        var data = new TestEntity { CreatedDate = new DateTime(2025, 1, 15) };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
        );

        Assert.Contains("Created Date", cut.Markup);
        Assert.Contains("type=\"date\"", cut.Markup);
        Assert.Contains("2025-01-15", cut.Markup);
    }

    [Fact]
    public void DetailPanel_RendersReadOnlyField_Correctly()
    {
        var fields = new List<FieldConfig>
        {
            new FieldConfig { Key = "Id", Label = "ID", ReadOnly = true },
        };

        var data = new TestEntity { Id = 123 };

        var cut = RenderComponent<DetailPanel<TestEntity>>(parameters => parameters
            .Add(p => p.Fields, fields)
            .Add(p => p.Data, data)
        );

        Assert.Contains("ID", cut.Markup);
        Assert.Contains("123", cut.Markup);
        // Read-only fields are rendered as divs, not inputs
        Assert.Contains("bg-gray-50", cut.Markup);
    }
}

// Test entity for DetailPanel tests
public class TestEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}
