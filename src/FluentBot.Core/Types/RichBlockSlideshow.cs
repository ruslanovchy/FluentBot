using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A slideshow, corresponding to the custom HTML tag &lt;tg-slideshow&gt; .
/// </summary>
public class RichBlockSlideshow : RichBlock
{
    /// <summary>
    /// Type of the block, always “slideshow”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Elements of the slideshow
    /// </summary>
    [JsonPropertyName("blocks")]
    [JsonRequired]
    public IEnumerable<RichBlock> Blocks { get; set; } = [];

    /// <summary>
    /// Optional. Caption of the block
    /// </summary>
    [JsonPropertyName("caption")]
    public RichBlockCaption? Caption { get; set; }
}
