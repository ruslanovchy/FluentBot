using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A text with a bank card number.
/// </summary>
public class RichTextBankCardNumber : RichText
{
    /// <summary>
    /// Type of the rich text, always “bank_card_number”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.BankCardNumber;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The bank card number
    /// </summary>
    [JsonPropertyName("bank_card_number")]
    [JsonRequired]
    public string BankCardNumber { get; set; } = null!;
}
