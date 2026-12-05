using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block quotation, corresponding to the HTML tag &lt;blockquote&gt; with the custom attribute
/// "expandable" .
/// </summary>
public class RichBlockExpandableBlockQuotation : RichBlock
{
    /// <summary>
    /// Type of the block, always “expandable_blockquote”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.ExpandableBlockquote;

    /// <summary>
    /// Content of the block
    /// </summary>
    [JsonPropertyName("blocks")]
    [JsonRequired]
    public IEnumerable<RichBlock> Blocks { get; set; } = [];

    /// <summary>
    /// Optional. Credit of the block
    /// </summary>
    [JsonPropertyName("credit")]
    public RichText? Credit { get; set; }
}
