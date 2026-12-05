using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A marked text.
/// </summary>
public class RichTextMarked : RichText
{
    /// <summary>
    /// Type of the rich text, always “marked”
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
