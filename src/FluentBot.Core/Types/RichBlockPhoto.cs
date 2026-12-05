using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a photo, corresponding to the HTML tag &lt;img&gt; .
/// </summary>
public class RichBlockPhoto : RichBlock
{
    /// <summary>
    /// Type of the block, always “photo”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Photo;

    /// <summary>
    /// Available sizes of the photo
    /// </summary>
    [JsonPropertyName("photo")]
    [JsonRequired]
    public IEnumerable<PhotoSize> Photo { get; set; } = [];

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
