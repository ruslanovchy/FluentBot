using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A text covered by a spoiler.
/// </summary>
public class RichTextSpoiler : RichText
{
    /// <summary>
    /// Type of the rich text, always “spoiler”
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
