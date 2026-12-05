using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<OwnedGiftType>))]
public enum OwnedGiftType
{
    [EnumMember(Value = "regular")]
    [JsonStringEnumMemberName("regular")]
    Regular,

    [EnumMember(Value = "unique")]
    [JsonStringEnumMemberName("unique")]
    Unique
}
