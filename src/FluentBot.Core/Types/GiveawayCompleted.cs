using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about the completion of a giveaway without public winners.
/// </summary>
public class GiveawayCompleted
{
    /// <summary>
    /// Number of winners in the giveaway
    /// </summary>
    [JsonPropertyName("winner_count")]
    [JsonRequired]
    public int WinnerCount { get; set; }

    /// <summary>
    /// Optional. Number of undistributed prizes
    /// </summary>
    [JsonPropertyName("unclaimed_prize_count")]
    public int? UnclaimedPrizeCount { get; set; }

    /// <summary>
    /// Optional. Message with the giveaway that was completed, if it wasn't deleted
    /// </summary>
    [JsonPropertyName("giveaway_message")]
    public Message? GiveawayMessage { get; set; }

    /// <summary>
    /// Optional. True , if the giveaway is a Telegram Star giveaway. Otherwise, currently, the giveaway is a
    /// Telegram Premium giveaway.
    /// </summary>
    [JsonPropertyName("is_star_giveaway")]
    public bool? IsStarGiveaway { get; set; }
}
