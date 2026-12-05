using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the background of a gift.
/// </summary>
public class GiftBackground
{
    /// <summary>
    /// Center color of the background in RGB format
    /// </summary>
    [JsonPropertyName("center_color")]
    [JsonRequired]
    public int CenterColor { get; set; }

    /// <summary>
    /// Edge color of the background in RGB format
    /// </summary>
    [JsonPropertyName("edge_color")]
    [JsonRequired]
    public int EdgeColor { get; set; }

    /// <summary>
    /// Text color of the background in RGB format
    /// </summary>
    [JsonPropertyName("text_color")]
    [JsonRequired]
    public int TextColor { get; set; }
}
