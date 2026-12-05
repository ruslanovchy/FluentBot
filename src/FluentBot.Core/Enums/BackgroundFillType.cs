using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<BackgroundFillType>))]
public enum BackgroundFillType
{
    [EnumMember(Value = "solid")]
    [JsonStringEnumMemberName("solid")]
    Solid,

    [EnumMember(Value = "gradient")]
    [JsonStringEnumMemberName("gradient")]
    Gradient,

    [EnumMember(Value = "freeform_gradient")]
    [JsonStringEnumMemberName("freeform_gradient")]
    FreeformGradient
}