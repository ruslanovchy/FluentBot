using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the rating of a user based on their Telegram Star spending.
/// </summary>
public class UserRating
{
    /// <summary>
    /// Current level of the user, indicating their reliability when purchasing digital goods and services. A
    /// higher level suggests a more trustworthy customer; a negative level is likely a reason for concern.
    /// </summary>
    [JsonPropertyName("level")]
    [JsonRequired]
    public int Level { get; set; }

    /// <summary>
    /// Numerical value of the user's rating; the higher the rating, the better
    /// </summary>
    [JsonPropertyName("rating")]
    [JsonRequired]
    public int Rating { get; set; }

    /// <summary>
    /// The rating value required to get the current level
    /// </summary>
    [JsonPropertyName("current_level_rating")]
    [JsonRequired]
    public int CurrentLevelRating { get; set; }

    /// <summary>
    /// Optional. The rating value required to get to the next level; omitted if the maximum level was reached
    /// </summary>
    [JsonPropertyName("next_level_rating")]
    public int? NextLevelRating { get; set; }
}
