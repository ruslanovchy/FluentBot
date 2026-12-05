using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is automatically filled based on the selected colors.
/// </summary>
public class BackgroundTypeFill : BackgroundType
{
    /// <summary>
    /// Type of the background, always “fill”
    /// </summary>
    [JsonIgnore]
    public override BackgroundTypeKind Type => BackgroundTypeKind.Fill;

    /// <summary>
    /// The background fill
    /// </summary>
    [JsonPropertyName("fill")]
    [JsonRequired]
    public BackgroundFill Fill { get; set; } = null!;

    /// <summary>
    /// Dimming of the background in dark themes, as a percentage; 0-100
    /// </summary>
    [JsonPropertyName("dark_theme_dimming")]
    [JsonRequired]
    public int DarkThemeDimming { get; set; }
}
