using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A text with a link.
/// </summary>
public class RichTextUrl : RichText
{
    /// <summary>
    /// Type of the rich text, always “url”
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

    /// <summary>
    /// URL of the link
    /// </summary>
    [JsonPropertyName("url")]
    [JsonRequired]
    public string Url { get; set; } = null!;
}
