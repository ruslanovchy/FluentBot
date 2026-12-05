using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A link to an anchor.
/// </summary>
public class RichTextAnchorLink : RichText
{
    /// <summary>
    /// Type of the rich text, always “anchor_link”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.AnchorLink;

    /// <summary>
    /// The link text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The name of the anchor. If the name is empty, then the link brings the user back to the top of the
    /// message.
    /// </summary>
    [JsonPropertyName("anchor_name")]
    [JsonRequired]
    public string AnchorName { get; set; } = null!;
}
