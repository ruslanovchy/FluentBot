using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about changes to a user payment subscription toward the current bot.
/// </summary>
public class BotSubscriptionUpdated
{
    /// <summary>
    /// User who subscribed for payments toward the bot
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// Bot-specified invoice payload
    /// </summary>
    [JsonPropertyName("invoice_payload")]
    [JsonRequired]
    public string InvoicePayload { get; set; } = null!;

    /// <summary>
    /// The new state of the subscription. Currently, it can be one of “canceled” if the user canceled the
    /// subscription, “active” if the user re-enabled a previously canceled subscription, or “failed” if payment
    /// for the subscription failed.
    /// </summary>
    [JsonPropertyName("state")]
    [JsonRequired]
    public string State { get; set; } = null!;
}
