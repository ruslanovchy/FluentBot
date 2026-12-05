using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes an emoji. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(EmojiTypeEmoji), "emoji")]
[JsonDerivedType(typeof(EmojiTypeCustomEmoji), "custom_emoji")]
public abstract class EmojiType
{
    /// <summary>
    /// Type of the emoji
    /// </summary>
    [JsonPropertyName("type")]
    public abstract EmojiTypeKind Type { get; }
}
