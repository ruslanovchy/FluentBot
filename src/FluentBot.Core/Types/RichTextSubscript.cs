using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A subscript text.
/// </summary>
public class RichTextSubscript : RichText
{
    /// <summary>
    /// Type of the rich text, always “subscript”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Subscript;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
