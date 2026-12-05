using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A strikethrough text.
/// </summary>
public class RichTextStrikethrough : RichText
{
    /// <summary>
    /// Type of the rich text, always “strikethrough”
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
