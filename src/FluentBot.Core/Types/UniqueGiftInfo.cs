using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about a unique gift that was sent or received.
/// </summary>
public class UniqueGiftInfo
{
    /// <summary>
    /// Information about the gift
    /// </summary>
    [JsonPropertyName("gift")]
    [JsonRequired]
    public UniqueGift Gift { get; set; } = null!;

    /// <summary>
    /// Origin of the gift. Currently, either “upgrade” for gifts upgraded from regular gifts, “transfer” for
    /// gifts transferred from other users or channels, “resale” for gifts bought from other users,
    /// “gifted_upgrade” for upgrades purchased after the gift was sent, or “offer” for gifts bought or sold
    /// through gift purchase offers.
    /// </summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; set; } = null!;

    /// <summary>
    /// Optional. Text of the message that was added to the gift
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the text
    /// </summary>
    [JsonPropertyName("entities")]
    public IEnumerable<MessageEntity>? Entities { get; set; }

    /// <summary>
    /// Optional. True , if the sender and gift text are shown only to the gift receiver; otherwise, everyone
    /// will be able to see them
    /// </summary>
    [JsonPropertyName("is_private")]
    public bool? IsPrivate { get; set; }

    /// <summary>
    /// Optional. For gifts bought from other users, the currency in which the payment for the gift was done.
    /// Currently, one of “XTR” for Telegram Stars or “TON” for TON grams.
    /// </summary>
    [JsonPropertyName("last_resale_currency")]
    public string? LastResaleCurrency { get; set; }

    /// <summary>
    /// Optional. For gifts bought from other users, the price paid for the gift in either Telegram Stars or
    /// nanograms
    /// </summary>
    [JsonPropertyName("last_resale_amount")]
    public int? LastResaleAmount { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the received gift for the bot; only present for gifts received on behalf
    /// of business accounts
    /// </summary>
    [JsonPropertyName("owned_gift_id")]
    public string? OwnedGiftId { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that must be paid to transfer the gift; omitted if the bot cannot
    /// transfer the gift
    /// </summary>
    [JsonPropertyName("transfer_star_count")]
    public int? TransferStarCount { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the gift can be transferred. If it is in the past, then the
    /// gift can be transferred now.
    /// </summary>
    [JsonPropertyName("next_transfer_date")]
    public int? NextTransferDate { get; set; }
}
