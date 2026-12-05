using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A collage, corresponding to the custom HTML tag &lt;tg-collage&gt; .
/// </summary>
public class RichBlockCollage : RichBlock
{
    /// <summary>
    /// Type of the block, always “collage”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Collage;

    /// <summary>
    /// Elements of the collage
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
