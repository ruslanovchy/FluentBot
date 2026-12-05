using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media is a live photo .
/// </summary>
public class PaidMediaLivePhoto : PaidMedia
{
    /// <summary>
    /// Type of the paid media, always “live_photo”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The photo
    /// </summary>
    [JsonPropertyName("live_photo")]
    [JsonRequired]
    public LivePhoto LivePhoto { get; set; } = null!;
}
