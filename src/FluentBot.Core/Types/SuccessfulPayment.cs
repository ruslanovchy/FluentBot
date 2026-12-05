using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains basic information about a successful payment. Note that if the buyer initiates a
/// chargeback with the relevant payment provider following this transaction, the funds may be debited from
/// your balance. This is outside of Telegram's control.
/// </summary>
public class SuccessfulPayment
{
    /// <summary>
    /// Three-letter ISO 4217 currency code, or “XTR” for payments in Telegram Stars
    /// </summary>
    [JsonPropertyName("currency")]
    [JsonRequired]
    public string Currency { get; set; } = null!;

    /// <summary>
    /// Total price in the smallest units of the currency (integer, not float/double). For example, for a price
    /// of US$ 1.45 , total_amount = 145 . See the exp parameter in currencies.json ; it shows the number of
    /// digits past the decimal point for each currency (2 for the majority of currencies).
    /// </summary>
    [JsonPropertyName("total_amount")]
    [JsonRequired]
    public int TotalAmount { get; set; }

    /// <summary>
    /// Bot-specified invoice payload
    /// </summary>
    [JsonPropertyName("invoice_payload")]
    [JsonRequired]
    public string InvoicePayload { get; set; } = null!;

    /// <summary>
    /// Optional. Expiration date of the subscription, in Unix time; for recurring payments only
    /// </summary>
    [JsonPropertyName("subscription_expiration_date")]
    public int? SubscriptionExpirationDate { get; set; }

    /// <summary>
    /// Optional. True , if the payment is a recurring payment for a subscription
    /// </summary>
    [JsonPropertyName("is_recurring")]
    public bool? IsRecurring { get; set; }

    /// <summary>
    /// Optional. True , if the payment is the first payment for a subscription
    /// </summary>
    [JsonPropertyName("is_first_recurring")]
    public bool? IsFirstRecurring { get; set; }

    /// <summary>
    /// Optional. Identifier of the shipping option chosen by the user
    /// </summary>
    [JsonPropertyName("shipping_option_id")]
    public string? ShippingOptionId { get; set; }

    /// <summary>
    /// Optional. Order information provided by the user
    /// </summary>
    [JsonPropertyName("order_info")]
    public OrderInfo? OrderInfo { get; set; }

    /// <summary>
    /// Telegram payment identifier
    /// </summary>
    [JsonPropertyName("telegram_payment_charge_id")]
    [JsonRequired]
    public string TelegramPaymentChargeId { get; set; } = null!;

    /// <summary>
    /// Provider payment identifier
    /// </summary>
    [JsonPropertyName("provider_payment_charge_id")]
    [JsonRequired]
    public string ProviderPaymentChargeId { get; set; } = null!;
}
