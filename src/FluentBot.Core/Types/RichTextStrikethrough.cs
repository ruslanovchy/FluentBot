using FluentBot.Core.Enums;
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
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Strikethrough;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
