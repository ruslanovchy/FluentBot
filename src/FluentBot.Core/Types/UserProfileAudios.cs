using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents the audios displayed on a user's profile.
/// </summary>
public class UserProfileAudios
{
    /// <summary>
    /// Total number of profile audios for the target user
    /// </summary>
    [JsonPropertyName("total_count")]
    [JsonRequired]
    public int TotalCount { get; set; }

    /// <summary>
    /// Requested profile audios
    /// </summary>
    [JsonPropertyName("audios")]
    [JsonRequired]
    public IEnumerable<Audio> Audios { get; set; } = [];
}
