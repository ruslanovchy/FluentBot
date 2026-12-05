using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is a wallpaper in the JPEG format.
/// </summary>
public class BackgroundTypeWallpaper : BackgroundType
{
    /// <summary>
    /// Type of the background, always “wallpaper”
    /// </summary>
    [JsonIgnore]
    public override BackgroundTypeKind Type => BackgroundTypeKind.Wallpaper;

    /// <summary>
    /// Document with the wallpaper
    /// </summary>
    [JsonPropertyName("document")]
    [JsonRequired]
    public Document Document { get; set; } = null!;

    /// <summary>
    /// Dimming of the background in dark themes, as a percentage; 0-100
    /// </summary>
    [JsonPropertyName("dark_theme_dimming")]
    [JsonRequired]
    public int DarkThemeDimming { get; set; }

    /// <summary>
    /// Optional. True , if the wallpaper is downscaled to fit in a 450x450 square and then box-blurred with
    /// radius 12
    /// </summary>
    [JsonPropertyName("is_blurred")]
    public bool? IsBlurred { get; set; }

    /// <summary>
    /// Optional. True , if the background moves slightly when the device is tilted
    /// </summary>
    [JsonPropertyName("is_moving")]
    public bool? IsMoving { get; set; }
}
