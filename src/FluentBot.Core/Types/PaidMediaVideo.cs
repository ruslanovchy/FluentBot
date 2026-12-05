using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media is a video.
/// </summary>
public class PaidMediaVideo : PaidMedia
{
    /// <summary>
    /// Type of the paid media, always “video”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The video
    /// </summary>
    [JsonPropertyName("video")]
    [JsonRequired]
    public Video Video { get; set; } = null!;
}
