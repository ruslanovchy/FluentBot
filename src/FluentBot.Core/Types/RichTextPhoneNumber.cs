using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A text with a phone number.
/// </summary>
public class RichTextPhoneNumber : RichText
{
    /// <summary>
    /// Type of the rich text, always “phone_number”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.PhoneNumber;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The phone number
    /// </summary>
    [JsonPropertyName("phone_number")]
    [JsonRequired]
    public string PhoneNumber { get; set; } = null!;
}
