using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about the color scheme for a user's name, message replies and link
/// previews based on a unique gift.
/// </summary>
public class UniqueGiftColors
{
    /// <summary>
    /// Custom emoji identifier of the unique gift's model
    /// </summary>
    [JsonPropertyName("model_custom_emoji_id")]
    [JsonRequired]
    public string ModelCustomEmojiId { get; set; } = null!;

    /// <summary>
    /// Custom emoji identifier of the unique gift's symbol
    /// </summary>
    [JsonPropertyName("symbol_custom_emoji_id")]
    [JsonRequired]
    public string SymbolCustomEmojiId { get; set; } = null!;

    /// <summary>
    /// Main color used in light themes; RGB format
    /// </summary>
    [JsonPropertyName("light_theme_main_color")]
    [JsonRequired]
    public int LightThemeMainColor { get; set; }

    /// <summary>
    /// List of 1-3 additional colors used in light themes; RGB format
    /// </summary>
    [JsonPropertyName("light_theme_other_colors")]
    [JsonRequired]
    public IEnumerable<int> LightThemeOtherColors { get; set; } = [];

    /// <summary>
    /// Main color used in dark themes; RGB format
    /// </summary>
    [JsonPropertyName("dark_theme_main_color")]
    [JsonRequired]
    public int DarkThemeMainColor { get; set; }

    /// <summary>
    /// List of 1-3 additional colors used in dark themes; RGB format
    /// </summary>
    [JsonPropertyName("dark_theme_other_colors")]
    [JsonRequired]
    public IEnumerable<int> DarkThemeOtherColors { get; set; } = [];
}
