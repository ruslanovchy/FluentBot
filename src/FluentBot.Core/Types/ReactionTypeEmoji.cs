using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The reaction is based on an emoji.
/// </summary>
public class ReactionTypeEmoji : ReactionType
{
    /// <summary>
    /// Type of the reaction, always “emoji”
    /// </summary>
    [JsonIgnore]
    public override ReactionTypeKind Type => ReactionTypeKind.Emoji;

    /// <summary>
    /// Reaction emoji. Currently, it can be one of " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "
    /// ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "
    /// ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "
    /// ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ".
    /// </summary>
    [JsonPropertyName("emoji")]
    [JsonRequired]
    public string Emoji { get; set; } = null!;
}
