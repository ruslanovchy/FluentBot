using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about a chat boost.
/// </summary>
public class ChatBoost
{
    /// <summary>
    /// Unique identifier of the boost
    /// </summary>
    [JsonPropertyName("boost_id")]
    [JsonRequired]
    public string BoostId { get; set; } = null!;

    /// <summary>
    /// Point in time (Unix timestamp) when the chat was boosted
    /// </summary>
    [JsonPropertyName("add_date")]
    [JsonRequired]
    public int AddDate { get; set; }

    /// <summary>
    /// Point in time (Unix timestamp) when the boost will automatically expire, unless the booster's Telegram
    /// Premium subscription is prolonged
    /// </summary>
    [JsonPropertyName("expiration_date")]
    [JsonRequired]
    public int ExpirationDate { get; set; }

    /// <summary>
    /// Source of the added boost
    /// </summary>
    [JsonPropertyName("source")]
    [JsonRequired]
    public ChatBoostSource Source { get; set; } = null!;
}
