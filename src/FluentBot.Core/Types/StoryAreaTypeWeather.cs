using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a story area containing weather information. Currently, a story can have up to 3 weather areas.
/// </summary>
public class StoryAreaTypeWeather : StoryAreaType
{
    /// <summary>
    /// Type of the area, always “weather”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Temperature, in degrees Celsius
    /// </summary>
    [JsonPropertyName("temperature")]
    [JsonRequired]
    public float Temperature { get; set; }

    /// <summary>
    /// Emoji representing the weather
    /// </summary>
    [JsonPropertyName("emoji")]
    [JsonRequired]
    public string Emoji { get; set; } = null!;

    /// <summary>
    /// A color of the area background in the ARGB format
    /// </summary>
    [JsonPropertyName("background_color")]
    [JsonRequired]
    public int BackgroundColor { get; set; }
}
