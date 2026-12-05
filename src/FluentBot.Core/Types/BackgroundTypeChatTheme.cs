using FluentBot.Core.Enums;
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
    [JsonIgnore]
    public override BackgroundTypeKind Type => BackgroundTypeKind.ChatTheme;

    /// <summary>
    /// Name of the chat theme, which is usually an emoji
    /// </summary>
    [JsonPropertyName("theme_name")]
    [JsonRequired]
    public string ThemeName { get; set; } = null!;
}
