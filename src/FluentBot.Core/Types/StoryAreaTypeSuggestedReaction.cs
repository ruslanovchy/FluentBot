using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a story area pointing to a suggested reaction. Currently, a story can have up to 5 suggested
/// reaction areas.
/// </summary>
public class StoryAreaTypeSuggestedReaction : StoryAreaType
{
    /// <summary>
    /// Type of the area, always “suggested_reaction”
    /// </summary>
    [JsonIgnore]
    public override StoryAreaTypeKind Type => StoryAreaTypeKind.SuggestedReaction;

    /// <summary>
    /// Type of the reaction
    /// </summary>
    [JsonPropertyName("reaction_type")]
    [JsonRequired]
    public ReactionType ReactionType { get; set; } = null!;

    /// <summary>
    /// Optional. Pass True if the reaction area has a dark background
    /// </summary>
    [JsonPropertyName("is_dark")]
    public bool? IsDark { get; set; }

    /// <summary>
    /// Optional. Pass True if the reaction area corner is flipped
    /// </summary>
    [JsonPropertyName("is_flipped")]
    public bool? IsFlipped { get; set; }
}
