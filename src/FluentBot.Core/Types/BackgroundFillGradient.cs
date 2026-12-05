using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is a gradient fill.
/// </summary>
public class BackgroundFillGradient : BackgroundFill
{
    /// <summary>
    /// Type of the background fill, always “gradient”
    /// </summary>
    [JsonIgnore]
    public override BackgroundFillType Type => BackgroundFillType.Gradient;

    /// <summary>
    /// Top color of the gradient in the RGB24 format
    /// </summary>
    [JsonPropertyName("top_color")]
    [JsonRequired]
    public int TopColor { get; set; }

    /// <summary>
    /// Bottom color of the gradient in the RGB24 format
    /// </summary>
    [JsonPropertyName("bottom_color")]
    [JsonRequired]
    public int BottomColor { get; set; }

    /// <summary>
    /// Clockwise rotation angle of the background fill in degrees; 0-359
    /// </summary>
    [JsonPropertyName("rotation_angle")]
    [JsonRequired]
    public int RotationAngle { get; set; }
}
