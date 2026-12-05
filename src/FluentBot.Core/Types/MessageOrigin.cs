using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the origin of a message. It can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(MessageOriginUser), "user")]
[JsonDerivedType(typeof(MessageOriginHiddenUser), "hidden_user")]
[JsonDerivedType(typeof(MessageOriginChat), "chat")]
[JsonDerivedType(typeof(MessageOriginChannel), "channel")]
public abstract class MessageOrigin
{
    /// <summary>
    /// Type of the message origin
    /// </summary>
    [JsonPropertyName("type")]
    public abstract MessageOriginType Type { get; }
}
