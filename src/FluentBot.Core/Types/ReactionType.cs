using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the type of a reaction. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ReactionTypeEmoji), "emoji")]
[JsonDerivedType(typeof(ReactionTypeCustomEmoji), "custom_emoji")]
[JsonDerivedType(typeof(ReactionTypePaid), "paid")]
public abstract class ReactionType
{
    /// <summary>
    /// Type of the reaction
    /// </summary>
    [JsonPropertyName("type")]
    public abstract ReactionTypeKind Type { get; }
}
