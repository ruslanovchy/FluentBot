using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<PaidMediaType>))]
public enum PaidMediaType
{
    [EnumMember(Value = "live_photo")]
    [JsonStringEnumMemberName("live_photo")]
    LivePhoto,

    [EnumMember(Value = "photo")]
    [JsonStringEnumMemberName("photo")]
    Photo,

    [EnumMember(Value = "preview")]
    [JsonStringEnumMemberName("preview")]
    Preview,

    [EnumMember(Value = "video")]
    [JsonStringEnumMemberName("video")]
    Video,
}
