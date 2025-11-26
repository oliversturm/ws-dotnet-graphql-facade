namespace frontend_blazor.Models;

public class FieldConfig
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool ReadOnly { get; set; } = false;
    public string? Type { get; set; } // "text", "textarea", "number", "checkbox", "select", "date"
    public int? Rows { get; set; } // For textarea
    public string? Step { get; set; } // For number input
    public List<SelectOption>? Options { get; set; } // For select
}

public class SelectOption
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class ColumnConfig
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public Func<object, string>? Render { get; set; } // Optional custom renderer
}
