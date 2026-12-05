using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a clickable area on a story media.
/// </summary>
public class StoryArea
{
    /// <summary>
    /// Position of the area
    /// </summary>
    [JsonPropertyName("position")]
    [JsonRequired]
    public AreaPosition Position { get; set; } = null!;

    /// <summary>
    /// Type of the area
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public StoryAreaType Type { get; set; } = null!;
}
