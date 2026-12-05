using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media is a photo.
/// </summary>
public class PaidMediaPhoto : PaidMedia
{
    /// <summary>
    /// Type of the paid media, always “photo”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The photo
    /// </summary>
    [JsonPropertyName("photo")]
    [JsonRequired]
    public IEnumerable<PhotoSize> Photo { get; set; } = [];
}
