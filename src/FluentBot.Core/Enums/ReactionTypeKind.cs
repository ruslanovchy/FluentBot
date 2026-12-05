using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ReactionTypeKind>))]
public enum ReactionTypeKind
{
    [EnumMember(Value = "emoji")]
    [JsonStringEnumMemberName("emoji")]
    Emoji,

    [EnumMember(Value = "custom_emoji")]
    [JsonStringEnumMemberName("custom_emoji")]
    CustomEmoji,

    [EnumMember(Value = "paid")]
    [JsonStringEnumMemberName("paid")]
    Paid
}