using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// An italicized text.
/// </summary>
public class RichTextItalic : RichText
{
    /// <summary>
    /// Type of the rich text, always “italic”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
