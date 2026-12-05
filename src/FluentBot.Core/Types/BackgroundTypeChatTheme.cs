using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is taken directly from a built-in chat theme.
/// </summary>
public class BackgroundTypeChatTheme : BackgroundType
{
    /// <summary>
    /// Type of the background, always “chat_theme”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Name of the chat theme, which is usually an emoji
    /// </summary>
    [JsonPropertyName("theme_name")]
    [JsonRequired]
    public string ThemeName { get; set; } = null!;
}
