using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a boost added to a chat or changed.
/// </summary>
public class ChatBoostUpdated
{
    /// <summary>
    /// Chat which was boosted
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Information about the chat boost
    /// </summary>
    [JsonPropertyName("boost")]
    [JsonRequired]
    public ChatBoost Boost { get; set; } = null!;
}
