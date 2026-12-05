using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A custom emoji.
/// </summary>
public class RichTextCustomEmoji : RichText
{
    /// <summary>
    /// Type of the rich text, always “custom_emoji”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.CustomEmoji;

    /// <summary>
    /// Unique identifier of the custom emoji. Use getCustomEmojiStickers to get full information about the
    /// sticker.
    /// </summary>
    [JsonPropertyName("custom_emoji_id")]
    [JsonRequired]
    public string CustomEmojiId { get; set; } = null!;

    /// <summary>
    /// Alternative emoji for the custom emoji
    /// </summary>
    [JsonPropertyName("alternative_text")]
    [JsonRequired]
    public string AlternativeText { get; set; } = null!;
}
