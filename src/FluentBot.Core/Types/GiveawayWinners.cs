using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a message about the completion of a giveaway with public winners.
/// </summary>
public class GiveawayWinners
{
    /// <summary>
    /// The chat that created the giveaway
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Identifier of the message with the giveaway in the chat
    /// </summary>
    [JsonPropertyName("giveaway_message_id")]
    [JsonRequired]
    public int GiveawayMessageId { get; set; }

    /// <summary>
    /// Point in time (Unix timestamp) when winners of the giveaway were selected
    /// </summary>
    [JsonPropertyName("winners_selection_date")]
    [JsonRequired]
    public int WinnersSelectionDate { get; set; }

    /// <summary>
    /// Total number of winners in the giveaway
    /// </summary>
    [JsonPropertyName("winner_count")]
    [JsonRequired]
    public int WinnerCount { get; set; }

    /// <summary>
    /// List of up to 100 winners of the giveaway
    /// </summary>
    [JsonPropertyName("winners")]
    [JsonRequired]
    public IEnumerable<User> Winners { get; set; } = [];

    /// <summary>
    /// Optional. The number of other chats the user had to join in order to be eligible for the giveaway
    /// </summary>
    [JsonPropertyName("additional_chat_count")]
    public int? AdditionalChatCount { get; set; }

    /// <summary>
    /// Optional. The number of Telegram Stars that were split between giveaway winners; for Telegram Star
    /// giveaways only
    /// </summary>
    [JsonPropertyName("prize_star_count")]
    public int? PrizeStarCount { get; set; }

    /// <summary>
    /// Optional. The number of months the Telegram Premium subscription won from the giveaway will be active
    /// for; for Telegram Premium giveaways only
    /// </summary>
    [JsonPropertyName("premium_subscription_month_count")]
    public int? PremiumSubscriptionMonthCount { get; set; }

    /// <summary>
    /// Optional. Number of undistributed prizes
    /// </summary>
    [JsonPropertyName("unclaimed_prize_count")]
    public int? UnclaimedPrizeCount { get; set; }

    /// <summary>
    /// Optional. True , if only users who had joined the chats after the giveaway started were eligible to win
    /// </summary>
    [JsonPropertyName("only_new_members")]
    public bool? OnlyNewMembers { get; set; }

    /// <summary>
    /// Optional. True , if the giveaway was canceled because the payment for it was refunded
    /// </summary>
    [JsonPropertyName("was_refunded")]
    public bool? WasRefunded { get; set; }

    /// <summary>
    /// Optional. Description of an additional giveaway prize
    /// </summary>
    [JsonPropertyName("prize_description")]
    public string? PrizeDescription { get; set; }
}
