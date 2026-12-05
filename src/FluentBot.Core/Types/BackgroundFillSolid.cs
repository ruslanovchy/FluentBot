using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is filled using the selected color.
/// </summary>
public class BackgroundFillSolid : BackgroundFill
{
    /// <summary>
    /// Type of the background fill, always “solid”
    /// </summary>
    [JsonIgnore]
    public override BackgroundFillType Type => BackgroundFillType.Solid;

    /// <summary>
    /// The color of the background fill in the RGB24 format
    /// </summary>
    [JsonPropertyName("color")]
    [JsonRequired]
    public int Color { get; set; }
}
