using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A custom emoji.
/// </summary>
public class EmojiTypeCustomEmoji : EmojiType
{
    /// <summary>
    /// Type of the emoji, always “custom_emoji”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Identifier of the custom emoji. Use getCustomEmojiStickers to get full information about the sticker.
    /// </summary>
    [JsonPropertyName("custom_emoji_id")]
    [JsonRequired]
    public string CustomEmojiId { get; set; } = null!;
}
