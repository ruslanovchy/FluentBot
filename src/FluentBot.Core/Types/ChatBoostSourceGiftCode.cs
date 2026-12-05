using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The boost was obtained by the creation of Telegram Premium gift codes to boost a chat. Each such code
/// boosts the chat 4 times for the duration of the corresponding Telegram Premium subscription.
/// </summary>
public class ChatBoostSourceGiftCode : ChatBoostSource
{
    /// <summary>
    /// Source of the boost, always “gift_code”
    /// </summary>
    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; set; } = null!;

    /// <summary>
    /// User for whom the gift code was created
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;
}
