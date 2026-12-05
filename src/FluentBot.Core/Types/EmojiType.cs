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
}
