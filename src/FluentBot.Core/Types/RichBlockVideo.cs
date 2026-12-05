using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a video, corresponding to the HTML tag &lt;video&gt; .
/// </summary>
public class RichBlockVideo : RichBlock
{
    /// <summary>
    /// Type of the block, always “video”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Video;

    /// <summary>
    /// The video
    /// </summary>
    [JsonPropertyName("video")]
    [JsonRequired]
    public Video Video { get; set; } = null!;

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
