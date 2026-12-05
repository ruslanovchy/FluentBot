using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains basic information about a refunded payment.
/// </summary>
public class RefundedPayment
{
    /// <summary>
    /// Three-letter ISO 4217 currency code, or “XTR” for payments in Telegram Stars . Currently, always “XTR”.
    /// </summary>
    [JsonPropertyName("currency")]
    [JsonRequired]
    public string Currency { get; set; } = null!;

    /// <summary>
    /// Total refunded price in the smallest units of the currency (integer, not float/double). For example, for
    /// a price of US$ 1.45 , total_amount = 145 . See the exp parameter in currencies.json ; it shows the number
    /// of digits past the decimal point for each currency (2 for the majority of currencies).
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
    /// Telegram payment identifier
    /// </summary>
    [JsonPropertyName("telegram_payment_charge_id")]
    [JsonRequired]
    public string TelegramPaymentChargeId { get; set; } = null!;

    /// <summary>
    /// Optional. Provider payment identifier
    /// </summary>
    [JsonPropertyName("provider_payment_charge_id")]
    public string? ProviderPaymentChargeId { get; set; }
}
