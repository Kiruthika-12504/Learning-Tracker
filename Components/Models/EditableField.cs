// In BlazorApp3.Models
public class EditableFieldModel
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public bool IsEditing { get; set; } = false;
}
