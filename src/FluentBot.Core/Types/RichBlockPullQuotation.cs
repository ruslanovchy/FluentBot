using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A quotation with centered text, loosely corresponding to the HTML tag &lt;aside&gt; .
/// </summary>
public class RichBlockPullQuotation : RichBlock
{
    /// <summary>
    /// Type of the block, always “pullquote”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Pullquote;

    /// <summary>
    /// Text of the block
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// Optional. Credit of the block
    /// </summary>
    [JsonPropertyName("credit")]
    public RichText? Credit { get; set; }
}
