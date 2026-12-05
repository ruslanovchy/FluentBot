using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a music file, corresponding to the HTML tag &lt;audio&gt; .
/// </summary>
public class RichBlockAudio : RichBlock
{
    /// <summary>
    /// Type of the block, always “audio”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The audio
    /// </summary>
    [JsonPropertyName("audio")]
    [JsonRequired]
    public Audio Audio { get; set; } = null!;

    /// <summary>
    /// Optional. Caption of the block
    /// </summary>
    [JsonPropertyName("caption")]
    public RichBlockCaption? Caption { get; set; }
}
