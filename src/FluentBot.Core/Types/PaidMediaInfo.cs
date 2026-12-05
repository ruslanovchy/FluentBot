using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the paid media added to a message.
/// </summary>
public class PaidMediaInfo
{
    /// <summary>
    /// The number of Telegram Stars that must be paid to buy access to the media
    /// </summary>
    [JsonPropertyName("star_count")]
    [JsonRequired]
    public int StarCount { get; set; }

    /// <summary>
    /// Information about the paid media
    /// </summary>
    [JsonPropertyName("paid_media")]
    [JsonRequired]
    public IEnumerable<PaidMedia> PaidMedia { get; set; } = [];
}
