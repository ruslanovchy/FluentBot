using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A reference.
/// </summary>
public class RichTextReference : RichText
{
    /// <summary>
    /// Type of the rich text, always “reference”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Text of the reference
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The name of the reference
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
