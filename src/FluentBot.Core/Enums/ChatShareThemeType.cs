using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ChatShareThemeType>))]
public enum ChatShareThemeType
{
    [EnumMember(Value = "emoji")]
    [JsonStringEnumMemberName("emoji")]
    Emoji,

    [EnumMember(Value = "unique_gift")]
    [JsonStringEnumMemberName("unique_gift")]
    UniqueGift
}