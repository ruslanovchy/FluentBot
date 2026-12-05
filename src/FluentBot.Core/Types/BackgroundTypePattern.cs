using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is a .PNG or .TGV (gzipped subset of SVG with MIME type “application/x-tgwallpattern”)
/// pattern to be combined with the background fill chosen by the user.
/// </summary>
public class BackgroundTypePattern : BackgroundType
{
    /// <summary>
    /// Type of the background, always “pattern”
    /// </summary>
    [JsonIgnore]
    public override BackgroundTypeKind Type => BackgroundTypeKind.Pattern;

    /// <summary>
    /// Document with the pattern
    /// </summary>
    [JsonPropertyName("document")]
    [JsonRequired]
    public Document Document { get; set; } = null!;

    /// <summary>
    /// The background fill that is combined with the pattern
    /// </summary>
    [JsonPropertyName("fill")]
    [JsonRequired]
    public BackgroundFill Fill { get; set; } = null!;

    /// <summary>
    /// Intensity of the pattern when it is shown above the filled background; 0-100
    /// </summary>
    [JsonPropertyName("intensity")]
    [JsonRequired]
    public int Intensity { get; set; }

    /// <summary>
    /// Optional. True , if the background fill must be applied only to the pattern itself. All other pixels are
    /// black in this case. For dark themes only.
    /// </summary>
    [JsonPropertyName("is_inverted")]
    public bool? IsInverted { get; set; }

    /// <summary>
    /// Optional. True , if the background moves slightly when the device is tilted
    /// </summary>
    [JsonPropertyName("is_moving")]
    public bool? IsMoving { get; set; }
}
