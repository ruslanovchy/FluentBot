using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<BackgroundTypeKind>))]
public enum BackgroundTypeKind
{
    [EnumMember(Value = "fill")]
    [JsonStringEnumMemberName("fill")]
    Fill,

    [EnumMember(Value = "wallpaper")]
    [JsonStringEnumMemberName("wallpaper")]
    Wallpaper,

    [EnumMember(Value = "pattern")]
    [JsonStringEnumMemberName("pattern")]
    Pattern,

    [EnumMember(Value = "chat_theme")]
    [JsonStringEnumMemberName("chat_theme")]
    ChatTheme
}