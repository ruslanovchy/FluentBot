using FluentBot.Core.Enums;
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
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Anchor;

    /// <summary>
    /// The name of the anchor
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
