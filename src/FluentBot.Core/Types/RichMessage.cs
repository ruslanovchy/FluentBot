using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Rich formatted message.
/// </summary>
public class RichMessage
{
    /// <summary>
    /// Content of the message
    /// </summary>
    [JsonPropertyName("blocks")]
    [JsonRequired]
    public IEnumerable<RichBlock> Blocks { get; set; } = [];

    /// <summary>
    /// Optional. True , if the rich message must be shown right-to-left
    /// </summary>
    [JsonPropertyName("is_rtl")]
    public bool? IsRtl { get; set; }
}
