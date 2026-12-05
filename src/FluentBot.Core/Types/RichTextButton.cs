using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A button.
/// </summary>
public class RichTextButton : RichText
{
    /// <summary>
    /// Type of the rich text, always “button”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The button
    /// </summary>
    [JsonPropertyName("button")]
    [JsonRequired]
    public RichMessageButton Button { get; set; } = null!;
}
