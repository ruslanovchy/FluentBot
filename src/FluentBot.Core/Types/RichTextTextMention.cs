using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A mention of a Telegram user by their identifier.
/// </summary>
public class RichTextTextMention : RichText
{
    /// <summary>
    /// Type of the rich text, always “text_mention”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.TextMention;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The mentioned user
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;
}
