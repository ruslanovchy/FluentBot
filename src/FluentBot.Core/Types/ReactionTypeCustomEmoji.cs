using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The reaction is based on a custom emoji.
/// </summary>
public class ReactionTypeCustomEmoji : ReactionType
{
    /// <summary>
    /// Type of the reaction, always “custom_emoji”
    /// </summary>
    [JsonIgnore]
    public override ReactionTypeKind Type => ReactionTypeKind.CustomEmoji;

    /// <summary>
    /// Custom emoji identifier
    /// </summary>
    [JsonPropertyName("custom_emoji_id")]
    [JsonRequired]
    public string CustomEmojiId { get; set; } = null!;
}
