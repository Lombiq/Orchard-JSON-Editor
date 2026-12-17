namespace Lombiq.JsonEditor.Models;

public class JsonEditorTemplate
{
    /// <summary>
    /// Gets or sets the template name.
    /// </summary>
    public required string Text { get; set; }

    /// <summary>
    /// Gets or sets the template tooltip message.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Gets or sets the template technical name.
    /// </summary>
    public required string Field { get; set; }

    /// <summary>
    /// Gets or sets the content to be inserted.
    /// </summary>
    public required object Value { get; set; }
}
