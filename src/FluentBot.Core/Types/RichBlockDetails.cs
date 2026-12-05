using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// An expandable block for details disclosure, corresponding to the HTML tag &lt;details&gt; .
/// </summary>
public class RichBlockDetails : RichBlock
{
    /// <summary>
    /// Type of the block, always “details”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Details;

    /// <summary>
    /// Always shown summary of the block
    /// </summary>
    [JsonPropertyName("summary")]
    [JsonRequired]
    public RichText Summary { get; set; } = null!;

    /// <summary>
    /// Content of the block
    /// </summary>
    [JsonPropertyName("blocks")]
    [JsonRequired]
    public IEnumerable<RichBlock> Blocks { get; set; } = [];

    /// <summary>
    /// Optional. True , if the content of the block is visible by default
    /// </summary>
    [JsonPropertyName("is_open")]
    public bool? IsOpen { get; set; }
}
