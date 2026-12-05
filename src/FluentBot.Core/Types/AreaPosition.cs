using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class AreaPosition
{
    /// <summary>
    /// The abscissa of the area's center, as a percentage of the media or the card width
    /// </summary>
    [JsonPropertyName("x_percentage")]
    public float XPercentage { get; set; }

    /// <summary>
    /// The ordinate of the area's center, as a percentage of the media or the card height
    /// </summary>
    [JsonPropertyName("y_percentage")]
    public float YPercentage { get; set; }

    /// <summary>
    /// The width of the area's rectangle, as a percentage of the media or the card width
    /// </summary>
    [JsonPropertyName("width_percentage")]
    public float WidthPercentage { get; set; }

    /// <summary>
    /// The height of the area's rectangle, as a percentage of the media or the card height
    /// </summary>
    [JsonPropertyName("height_percentage")]
    public float HeightPercentage { get; set; }

    /// <summary>
    /// The clockwise rotation angle of the rectangle, in degrees; 0-360
    /// </summary>
    [JsonPropertyName("rotation_angle")]
    public float RotationAngle { get; set; }

    /// <summary>
    /// The radius of the rectangle corner rounding, as a percentage of the media or the card width
    /// </summary>
    [JsonPropertyName("corner_radius_percentage")]
    public float CornerRadiusPercentage { get; set; }
}
