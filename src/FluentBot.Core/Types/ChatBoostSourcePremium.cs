using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The boost was obtained by subscribing to Telegram Premium or by gifting a Telegram Premium subscription
/// to another user.
/// </summary>
public class ChatBoostSourcePremium : ChatBoostSource
{
    /// <summary>
    /// Source of the boost, always “premium”
    /// </summary>
    [JsonIgnore]
    public override ChatBoostSourceType Source => ChatBoostSourceType.Premium;

    /// <summary>
    /// User that boosted the chat
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;
}
