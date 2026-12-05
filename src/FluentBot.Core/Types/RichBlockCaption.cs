using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Caption of a rich formatted block.
/// </summary>
public class RichBlockCaption
{
    /// <summary>
    /// Block caption
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// Optional. Block credit which corresponds to the HTML tag &lt;cite&gt;
    /// </summary>
    [JsonPropertyName("credit")]
    public RichText? Credit { get; set; }
}
