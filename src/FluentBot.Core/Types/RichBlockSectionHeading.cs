using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A section heading, corresponding to the HTML tags &lt;h1&gt; , &lt;h2&gt; , &lt;h3&gt; , &lt;h4&gt; ,
/// &lt;h5&gt; , or &lt;h6&gt; .
/// </summary>
public class RichBlockSectionHeading : RichBlock
{
    /// <summary>
    /// Type of the block, always “heading”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Heading;

    /// <summary>
    /// Text of the block
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// Relative size of the text font; 1-6, 1 is the largest, 6 is the smallest
    /// </summary>
    [JsonPropertyName("size")]
    [JsonRequired]
    public int Size { get; set; }
}
