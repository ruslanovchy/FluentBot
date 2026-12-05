using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a gift received and owned by a user or a chat. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(OwnedGiftRegular), "regular")]
[JsonDerivedType(typeof(OwnedGiftUnique), "unique")]
public abstract class OwnedGift
{
    /// <summary>
    /// Type of the gift
    /// </summary>
    [JsonPropertyName("type")]
    public abstract OwnedGiftType Type { get; }
}
