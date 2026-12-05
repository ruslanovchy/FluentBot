using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a story area pointing to a location. Currently, a story can have up to 10 location areas.
/// </summary>
public class StoryAreaTypeLocation : StoryAreaType
{
    /// <summary>
    /// Type of the area, always “location”
    /// </summary>
    [JsonIgnore]
    public override StoryAreaTypeKind Type => StoryAreaTypeKind.Location;

    /// <summary>
    /// Location latitude in degrees
    /// </summary>
    [JsonPropertyName("latitude")]
    [JsonRequired]
    public float Latitude { get; set; }

    /// <summary>
    /// Location longitude in degrees
    /// </summary>
    [JsonPropertyName("longitude")]
    [JsonRequired]
    public float Longitude { get; set; }

    /// <summary>
    /// Optional. Address of the location
    /// </summary>
    [JsonPropertyName("address")]
    public LocationAddress? Address { get; set; }
}
