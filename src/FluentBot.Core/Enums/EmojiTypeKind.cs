using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<EmojiTypeKind>))]
public enum EmojiTypeKind
{
    [EnumMember(Value = "emoji")]
    [JsonStringEnumMemberName("emoji")]
    Emoji,

    [EnumMember(Value = "custom_emoji")]
    [JsonStringEnumMemberName("custom_emoji")]
    CustomEmoji
}
