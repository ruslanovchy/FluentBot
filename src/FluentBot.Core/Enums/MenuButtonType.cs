using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<MenuButtonType>))]
public enum MenuButtonType
{
    [EnumMember(Value = "commands")]
    [JsonStringEnumMemberName("commands")]
    Commands,

    [EnumMember(Value = "web_app")]
    [JsonStringEnumMemberName("web_app")]
    WebApp,

    [EnumMember(Value = "default")]
    [JsonStringEnumMemberName("default")]
    Default
}
