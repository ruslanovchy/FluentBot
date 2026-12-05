using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<StoryAreaTypeKind>))]
public enum StoryAreaTypeKind
{
    [EnumMember(Value = "location")]
    [JsonStringEnumMemberName("location")]
    Location,

    [EnumMember(Value = "suggested_reaction")]
    [JsonStringEnumMemberName("suggested_reaction")]
    SuggestedReaction,

    [EnumMember(Value = "link")]
    [JsonStringEnumMemberName("link")]
    Link,

    [EnumMember(Value = "weather")]
    [JsonStringEnumMemberName("weather")]
    Weather,

    [EnumMember(Value = "unique_gift")]
    [JsonStringEnumMemberName("unique_gift")]
    UniqueGift
}
