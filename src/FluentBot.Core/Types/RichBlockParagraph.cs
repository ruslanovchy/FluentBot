using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A text paragraph, corresponding to the HTML tag &lt;p&gt; .
/// </summary>
public class RichBlockParagraph : RichBlock
{
    /// <summary>
    /// Type of the block, always “paragraph”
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
