using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about a successful payment for a suggested post.
/// </summary>
public class SuggestedPostPaid
{
    /// <summary>
    /// Optional. Message containing the suggested post. Note that the Message object in this field will not
    /// contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("suggested_post_message")]
    public Message? SuggestedPostMessage { get; set; }

    /// <summary>
    /// Currency in which the payment was made. Currently, one of “XTR” for Telegram Stars or “TON” for TON
    /// grams.
    /// </summary>
    [JsonPropertyName("currency")]
    [JsonRequired]
    public string Currency { get; set; } = null!;

    /// <summary>
    /// Optional. The amount of the currency that was received by the channel in nanograms; for payments in TON
    /// grams only
    /// </summary>
    [JsonPropertyName("amount")]
    public int? Amount { get; set; }

    /// <summary>
    /// Optional. The amount of Telegram Stars that was received by the channel; for payments in Telegram Stars
    /// only
    /// </summary>
    [JsonPropertyName("star_amount")]
    public StarAmount? StarAmount { get; set; }
}
