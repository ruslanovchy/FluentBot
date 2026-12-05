using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// An underlined text.
/// </summary>
public class RichTextUnderline : RichText
{
    /// <summary>
    /// Type of the rich text, always “underline”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Underline;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
