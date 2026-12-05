using FluentBot.Core.Enums;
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
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Superscript;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
