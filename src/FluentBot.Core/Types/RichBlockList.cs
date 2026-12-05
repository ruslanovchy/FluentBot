using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A list of blocks, corresponding to the HTML tag &lt;ul&gt; or &lt;ol&gt; with multiple nested tags
/// &lt;li&gt; .
/// </summary>
public class RichBlockList : RichBlock
{
    /// <summary>
    /// Type of the block, always “list”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.List;

    /// <summary>
    /// Items of the list
    /// </summary>
    [JsonPropertyName("items")]
    [JsonRequired]
    public IEnumerable<RichBlockListItem> Items { get; set; } = [];
}
