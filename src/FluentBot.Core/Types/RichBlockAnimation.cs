using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with an animation, corresponding to the HTML tag &lt;video&gt; .
/// </summary>
public class RichBlockAnimation : RichBlock
{
    /// <summary>
    /// Type of the block, always “animation”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Animation;

    /// <summary>
    /// The animation
    /// </summary>
    [JsonPropertyName("animation")]
    [JsonRequired]
    public Animation Animation { get; set; } = null!;

    /// <summary>
    /// Optional. True , if the media preview is covered by a spoiler animation
    /// </summary>
    [JsonPropertyName("has_spoiler")]
    public bool? HasSpoiler { get; set; }

    /// <summary>
    /// Optional. Caption of the block
    /// </summary>
    [JsonPropertyName("caption")]
    public RichBlockCaption? Caption { get; set; }
}
