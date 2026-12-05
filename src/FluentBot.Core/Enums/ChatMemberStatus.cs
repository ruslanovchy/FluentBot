using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ChatMemberStatus>))]
public enum ChatMemberStatus
{
    [EnumMember(Value = "creator")]
    [JsonStringEnumMemberName("creator")]
    Creator,

    [EnumMember(Value = "administrator")]
    [JsonStringEnumMemberName("administrator")]
    Administrator,

    [EnumMember(Value = "member")]
    [JsonStringEnumMemberName("member")]
    Member,

    [EnumMember(Value = "restricted")]
    [JsonStringEnumMemberName("restricted")]
    Restricted,

    [EnumMember(Value = "left")]
    [JsonStringEnumMemberName("left")]
    Left,

    [EnumMember(Value = "kicked")]
    [JsonStringEnumMemberName("kicked")]
    Kicked
}