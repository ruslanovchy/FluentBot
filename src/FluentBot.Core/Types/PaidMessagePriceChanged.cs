using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about a change in the price of paid messages within a chat.
/// </summary>
public class PaidMessagePriceChanged
{
    /// <summary>
    /// The new number of Telegram Stars that must be paid by non-administrator users of the supergroup chat for
    /// each sent message
    /// </summary>
    [JsonPropertyName("paid_message_star_count")]
    [JsonRequired]
    public int PaidMessageStarCount { get; set; }
}
