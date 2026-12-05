using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A text with an email address.
/// </summary>
public class RichTextEmailAddress : RichText
{
    /// <summary>
    /// Type of the rich text, always “email_address”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.EmailAddress;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The email address
    /// </summary>
    [JsonPropertyName("email_address")]
    [JsonRequired]
    public string EmailAddress { get; set; } = null!;
}
