using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A mention by a username.
/// </summary>
public class RichTextMention : RichText
{
    /// <summary>
    /// Type of the rich text, always “mention”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Mention;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The username
    /// </summary>
    [JsonPropertyName("username")]
    [JsonRequired]
    public string Username { get; set; } = null!;
}
