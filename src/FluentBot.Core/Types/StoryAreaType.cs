using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the type of a clickable area on a story. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(StoryAreaTypeLocation), "location")]
[JsonDerivedType(typeof(StoryAreaTypeSuggestedReaction), "suggested_reaction")]
[JsonDerivedType(typeof(StoryAreaTypeLink), "link")]
[JsonDerivedType(typeof(StoryAreaTypeWeather), "weather")]
[JsonDerivedType(typeof(StoryAreaTypeUniqueGift), "unique_gift")]
public abstract class StoryAreaType
{
    /// <summary>
    /// Type of the area
    /// </summary>
    [JsonPropertyName("type")]
    public abstract StoryAreaTypeKind Type { get; }
}
