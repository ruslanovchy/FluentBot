using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a message about a scheduled giveaway.
/// </summary>
public class Giveaway
{
    /// <summary>
    /// The list of chats which the user must join to participate in the giveaway
    /// </summary>
    [JsonPropertyName("chats")]
    [JsonRequired]
    public IEnumerable<Chat> Chats { get; set; } = [];

    /// <summary>
    /// Point in time (Unix timestamp) when winners of the giveaway will be selected
    /// </summary>
    [JsonPropertyName("winners_selection_date")]
    [JsonRequired]
    public int WinnersSelectionDate { get; set; }

    /// <summary>
    /// The number of users who are supposed to be selected as winners of the giveaway
    /// </summary>
    [JsonPropertyName("winner_count")]
    [JsonRequired]
    public int WinnerCount { get; set; }

    /// <summary>
    /// Optional. True , if only users who join the chats after the giveaway started should be eligible to win
    /// </summary>
    [JsonPropertyName("only_new_members")]
    public bool? OnlyNewMembers { get; set; }

    /// <summary>
    /// Optional. True , if the list of giveaway winners will be visible to everyone
    /// </summary>
    [JsonPropertyName("has_public_winners")]
    public bool? HasPublicWinners { get; set; }

    /// <summary>
    /// Optional. Description of an additional giveaway prize
    /// </summary>
    [JsonPropertyName("prize_description")]
    public string? PrizeDescription { get; set; }

    /// <summary>
    /// Optional. A list of two-letter ISO 3166-1 alpha-2 country codes indicating the countries from which
    /// eligible users for the giveaway must come. If empty, then all users can participate in the giveaway.
    /// Users with a phone number that was bought on Fragment can always participate in giveaways.
    /// </summary>
    [JsonPropertyName("country_codes")]
    public IEnumerable<string>? CountryCodes { get; set; }

    /// <summary>
    /// Optional. The number of Telegram Stars to be split between giveaway winners; for Telegram Star giveaways
    /// only
    /// </summary>
    [JsonPropertyName("prize_star_count")]
    public int? PrizeStarCount { get; set; }

    /// <summary>
    /// Optional. The number of months the Telegram Premium subscription won from the giveaway will be active
    /// for; for Telegram Premium giveaways only
    /// </summary>
    [JsonPropertyName("premium_subscription_month_count")]
    public int? PremiumSubscriptionMonthCount { get; set; }
}
