using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains basic information about an invoice.
/// </summary>
public class Invoice
{
    /// <summary>
    /// Product name
    /// </summary>
    [JsonPropertyName("title")]
    [JsonRequired]
    public string Title { get; set; } = null!;

    /// <summary>
    /// Product description
    /// </summary>
    [JsonPropertyName("description")]
    [JsonRequired]
    public string Description { get; set; } = null!;

    /// <summary>
    /// Unique bot deep-linking parameter that can be used to generate this invoice
    /// </summary>
    [JsonPropertyName("start_parameter")]
    [JsonRequired]
    public string StartParameter { get; set; } = null!;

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
}
