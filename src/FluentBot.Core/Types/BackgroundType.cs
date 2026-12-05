using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the type of a background. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(BackgroundTypeFill), "fill")]
[JsonDerivedType(typeof(BackgroundTypeWallpaper), "wallpaper")]
[JsonDerivedType(typeof(BackgroundTypePattern), "pattern")]
[JsonDerivedType(typeof(BackgroundTypeChatTheme), "chat_theme")]
public abstract class BackgroundType
{
    /// <summary>
    /// Type of the background
    /// </summary>
    [JsonPropertyName("type")]
    public abstract BackgroundTypeKind Type { get; }
}
