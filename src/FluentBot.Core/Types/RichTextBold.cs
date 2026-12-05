using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A bold text.
/// </summary>
public class RichTextBold : RichText
{
    /// <summary>
    /// Type of the rich text, always “bold”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Bold;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
