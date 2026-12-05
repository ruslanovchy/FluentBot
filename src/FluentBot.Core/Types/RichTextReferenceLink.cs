using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A link to a reference.
/// </summary>
public class RichTextReferenceLink : RichText
{
    /// <summary>
    /// Type of the rich text, always “reference_link”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The link text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The name of the reference
    /// </summary>
    [JsonPropertyName("reference_name")]
    [JsonRequired]
    public string ReferenceName { get; set; } = null!;
}
