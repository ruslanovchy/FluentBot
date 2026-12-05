using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media is a video.
/// </summary>
public class PaidMediaVideo : PaidMedia
{
    [JsonIgnore]
    public override PaidMediaType Type => PaidMediaType.Video;

    /// <summary>
    /// The video
    /// </summary>
    [JsonPropertyName("video")]
    [JsonRequired]
    public Video Video { get; set; } = null!;
}
