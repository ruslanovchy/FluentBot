using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a user's profile pictures.
/// </summary>
public class UserProfilePhotos
{
    /// <summary>
    /// Total number of profile pictures the target user has
    /// </summary>
    [JsonPropertyName("total_count")]
    [JsonRequired]
    public int TotalCount { get; set; }

    /// <summary>
    /// Requested profile pictures (in up to 4 sizes each)
    /// </summary>
    [JsonPropertyName("photos")]
    [JsonRequired]
    public IEnumerable<IEnumerable<PhotoSize>> Photos { get; set; } = [];
}
