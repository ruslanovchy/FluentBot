using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a story area pointing to a unique gift. Currently, a story can have at most 1 unique gift area.
/// </summary>
public class StoryAreaTypeUniqueGift : StoryAreaType
{
    /// <summary>
    /// Type of the area, always “unique_gift”
    /// </summary>
    [JsonIgnore]
    public override StoryAreaTypeKind Type => StoryAreaTypeKind.UniqueGift;

    /// <summary>
    /// Unique name of the gift
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
