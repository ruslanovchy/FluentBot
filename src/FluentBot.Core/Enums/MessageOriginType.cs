using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<MessageOriginType>))]
public enum MessageOriginType
{
    [EnumMember(Value = "user")]
    [JsonStringEnumMemberName("user")]
    User,

    [EnumMember(Value = "hidden_user")]
    [JsonStringEnumMemberName("hidden_user")]
    HiddenUser,

    [EnumMember(Value = "chat")]
    [JsonStringEnumMemberName("chat")]
    Chat,

    [EnumMember(Value = "channel")]
    [JsonStringEnumMemberName("channel")]
    Channel,
}
