using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the way a background is filled based on the selected colors. Currently, it can be
/// one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(BackgroundFillSolid), "solid")]
[JsonDerivedType(typeof(BackgroundFillGradient), "gradient")]
[JsonDerivedType(typeof(BackgroundFillFreeformGradient), "freeform_gradient")]
public abstract class BackgroundFill
{
    /// <summary>
    /// Type of the background fill
    /// </summary>
    [JsonPropertyName("type")]
    public abstract BackgroundFillType Type { get; }
}
