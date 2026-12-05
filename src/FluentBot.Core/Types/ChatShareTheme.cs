using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the theme of the screen for sharing a link to a user or a chat. Currently, it can
/// be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ChatShareThemeEmoji), "emoji")]
[JsonDerivedType(typeof(ChatShareThemeUniqueGift), "unique_gift")]
public abstract class ChatShareTheme
{
    /// <summary>
    /// Type of the theme, always “emoji”
    /// </summary>
    [JsonPropertyName("type")]
    public abstract ChatShareThemeType Type { get; }
}
