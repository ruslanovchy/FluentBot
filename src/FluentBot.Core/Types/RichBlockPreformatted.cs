using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A preformatted text block, corresponding to the nested HTML tags &lt;pre&gt; and &lt;code&gt; .
/// </summary>
public class RichBlockPreformatted : RichBlock
{
    /// <summary>
    /// Type of the block, always “pre”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Pre;

    /// <summary>
    /// Text of the block
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// Optional. The programming language of the text
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }
}
