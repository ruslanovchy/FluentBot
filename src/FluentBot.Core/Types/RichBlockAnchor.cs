using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with an anchor, corresponding to the HTML tag &lt;a&gt; with the attribute name .
/// </summary>
public class RichBlockAnchor : RichBlock
{
    /// <summary>
    /// Type of the block, always “anchor”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Anchor;

    /// <summary>
    /// The name of the anchor
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
