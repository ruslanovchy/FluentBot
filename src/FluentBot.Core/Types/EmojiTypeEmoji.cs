using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A regular emoji.
/// </summary>
public class EmojiTypeEmoji : EmojiType
{
    /// <summary>
    /// Type of the emoji, always “emoji”
    /// </summary>
    [JsonIgnore]
    public override EmojiTypeKind Type => EmojiTypeKind.Emoji;

    /// <summary>
    /// The emoji
    /// </summary>
    [JsonPropertyName("emoji")]
    [JsonRequired]
    public string Emoji { get; set; } = null!;
}
