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
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;
}
