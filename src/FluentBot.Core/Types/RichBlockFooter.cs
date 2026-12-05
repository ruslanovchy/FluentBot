using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A footer, corresponding to the HTML tag &lt;footer&gt; .
/// </summary>
public class RichBlockFooter : RichBlock
{
    /// <summary>
    /// Type of the block, always “footer”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Text of the block
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
