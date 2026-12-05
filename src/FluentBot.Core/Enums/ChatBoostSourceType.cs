using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ChatBoostSourceType>))]
public enum ChatBoostSourceType
{
    [EnumMember(Value = "premium")]
    [JsonStringEnumMemberName("premium")]
    Premium,

    [EnumMember(Value = "gift_code")]
    [JsonStringEnumMemberName("gift_code")]
    GiftCode,

    [EnumMember(Value = "giveaway")]
    [JsonStringEnumMemberName("giveaway")]
    Giveaway
}
