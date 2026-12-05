using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The theme with emoji placed on a background.
/// </summary>
public class ChatShareThemeEmoji : ChatShareTheme
{
    /// <summary>
    /// Type of the theme, always “emoji”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The emoji; 0-6 regular or custom emoji
    /// </summary>
    [JsonPropertyName("emojis")]
    [JsonRequired]
    public IEnumerable<EmojiType> Emojis { get; set; } = [];

    /// <summary>
    /// Optional. Identifier of the backdrop used as the background; omitted if the default background is used.
    /// Use getChatShareThemeBackdrops to get details about the backdrop.
    /// </summary>
    [JsonPropertyName("background_backdrop_id")]
    public int? BackgroundBackdropId { get; set; }
}
