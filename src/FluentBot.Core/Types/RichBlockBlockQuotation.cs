using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block quotation, corresponding to the HTML tag &lt;blockquote&gt; .
/// </summary>
public class RichBlockBlockQuotation : RichBlock
{
    /// <summary>
    /// Type of the block, always “blockquote”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Blockquote;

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
