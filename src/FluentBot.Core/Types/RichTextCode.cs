using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A monowidth text.
/// </summary>
public class RichTextCode : RichText
{
    /// <summary>
    /// Type of the rich text, always “code”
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
