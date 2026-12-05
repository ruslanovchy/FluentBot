using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the position of a rectangle area on a story media or a TON wallet card.
/// </summary>
public class AreaPosition
{
    /// <summary>
    /// The abscissa of the area's center, as a percentage of the media or the card width
    /// </summary>
    [JsonPropertyName("x_percentage")]
    [JsonRequired]
    public float XPercentage { get; set; }

    /// <summary>
    /// The ordinate of the area's center, as a percentage of the media or the card height
    /// </summary>
    [JsonPropertyName("y_percentage")]
    [JsonRequired]
    public float YPercentage { get; set; }

    /// <summary>
    /// The width of the area's rectangle, as a percentage of the media or the card width
    /// </summary>
    [JsonPropertyName("width_percentage")]
    [JsonRequired]
    public float WidthPercentage { get; set; }

    /// <summary>
    /// The height of the area's rectangle, as a percentage of the media or the card height
    /// </summary>
    [JsonPropertyName("height_percentage")]
    [JsonRequired]
    public float HeightPercentage { get; set; }

    /// <summary>
    /// The clockwise rotation angle of the rectangle, in degrees; 0-360
    /// </summary>
    [JsonPropertyName("rotation_angle")]
    [JsonRequired]
    public float RotationAngle { get; set; }

    /// <summary>
    /// The radius of the rectangle corner rounding, as a percentage of the media or the card width
    /// </summary>
    [JsonPropertyName("corner_radius_percentage")]
    [JsonRequired]
    public float CornerRadiusPercentage { get; set; }
}
