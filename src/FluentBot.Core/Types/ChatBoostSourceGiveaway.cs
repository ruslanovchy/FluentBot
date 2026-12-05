using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The boost was obtained by the creation of a Telegram Premium or a Telegram Star giveaway. This boosts the
/// chat 4 times for the duration of the corresponding Telegram Premium subscription for Telegram Premium
/// giveaways and prize_star_count / 500 times for one year for Telegram Star giveaways.
/// </summary>
public class ChatBoostSourceGiveaway : ChatBoostSource
{
    /// <summary>
    /// Source of the boost, always “giveaway”
    /// </summary>
    [JsonIgnore]
    public override ChatBoostSourceType Source => ChatBoostSourceType.Giveaway;

    /// <summary>
    /// Identifier of a message in the chat with the giveaway; the message could have been deleted already. May
    /// be 0 if the message isn't sent yet.
    /// </summary>
    [JsonPropertyName("giveaway_message_id")]
    [JsonRequired]
    public int GiveawayMessageId { get; set; }

    /// <summary>
    /// Optional. User that won the prize in the giveaway if any; for Telegram Premium giveaways only
    /// </summary>
    [JsonPropertyName("user")]
    public User? User { get; set; }

    /// <summary>
    /// Optional. The number of Telegram Stars to be split between giveaway winners; for Telegram Star giveaways
    /// only
    /// </summary>
    [JsonPropertyName("prize_star_count")]
    public int? PrizeStarCount { get; set; }

    /// <summary>
    /// Optional. True , if the giveaway was completed, but there was no user to win the prize
    /// </summary>
    [JsonPropertyName("is_unclaimed")]
    public bool? IsUnclaimed { get; set; }
}
