using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the source of a chat boost. It can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "source")]
[JsonDerivedType(typeof(ChatBoostSourcePremium), "premium")]
[JsonDerivedType(typeof(ChatBoostSourceGiftCode), "gift_code")]
[JsonDerivedType(typeof(ChatBoostSourceGiveaway), "giveaway")]
public abstract class ChatBoostSource
{
    /// <summary>
    /// Source of the boost
    /// </summary>
    [JsonPropertyName("source")]
    public abstract ChatBoostSourceType Source { get; }
}
