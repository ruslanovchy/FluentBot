using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// An anchor.
/// </summary>
public class RichTextAnchor : RichText
{
    /// <summary>
    /// Type of the rich text, always “anchor”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The name of the anchor
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
