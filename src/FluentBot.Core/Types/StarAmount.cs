using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes an amount of Telegram Stars.
/// </summary>
public class StarAmount
{
    /// <summary>
    /// Integer amount of Telegram Stars, rounded to 0; can be negative
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonRequired]
    public int Amount { get; set; }

    /// <summary>
    /// Optional. The number of 1/1000000000 shares of Telegram Stars; from -999999999 to 999999999; can be
    /// negative if and only if amount is non-positive
    /// </summary>
    [JsonPropertyName("nanostar_amount")]
    public int? NanostarAmount { get; set; }
}
