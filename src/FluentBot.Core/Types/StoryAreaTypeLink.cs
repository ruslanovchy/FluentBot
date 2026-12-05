using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a story area pointing to an HTTP or tg:// link. Currently, a story can have up to 3 link areas.
/// </summary>
public class StoryAreaTypeLink : StoryAreaType
{
    /// <summary>
    /// Type of the area, always “link”
    /// </summary>
    [JsonIgnore]
    public override StoryAreaTypeKind Type => StoryAreaTypeKind.Link;

    /// <summary>
    /// HTTP or tg:// URL to be opened when the area is clicked
    /// </summary>
    [JsonPropertyName("url")]
    [JsonRequired]
    public string Url { get; set; } = null!;
}
