using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A divider, corresponding to the HTML tag &lt;hr/&gt; .
/// </summary>
public class RichBlockDivider : RichBlock
{
    /// <summary>
    /// Type of the block, always “divider”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Divider;
}
