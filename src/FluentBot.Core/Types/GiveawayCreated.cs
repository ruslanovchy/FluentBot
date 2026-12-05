using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about the creation of a scheduled giveaway.
/// </summary>
public class GiveawayCreated
{
    /// <summary>
    /// Optional. The number of Telegram Stars to be split between giveaway winners; for Telegram Star giveaways
    /// only
    /// </summary>
    [JsonPropertyName("prize_star_count")]
    public int? PrizeStarCount { get; set; }
}
