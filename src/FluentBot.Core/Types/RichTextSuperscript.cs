using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A superscript text.
/// </summary>
public class RichTextSuperscript : RichText
{
    /// <summary>
    /// Type of the rich text, always “superscript”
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
