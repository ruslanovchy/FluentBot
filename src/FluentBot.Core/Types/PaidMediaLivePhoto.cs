using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media is a live photo .
/// </summary>
public class PaidMediaLivePhoto : PaidMedia
{
    [JsonIgnore]
    public override PaidMediaType Type => PaidMediaType.LivePhoto;

    /// <summary>
    /// The photo
    /// </summary>
    [JsonPropertyName("live_photo")]
    [JsonRequired]
    public LivePhoto LivePhoto { get; set; } = null!;
}
