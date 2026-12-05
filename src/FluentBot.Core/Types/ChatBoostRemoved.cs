using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a boost removed from a chat.
/// </summary>
public class ChatBoostRemoved
{
    /// <summary>
    /// Chat which was boosted
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Unique identifier of the boost
    /// </summary>
    [JsonPropertyName("boost_id")]
    [JsonRequired]
    public string BoostId { get; set; } = null!;

    /// <summary>
    /// Point in time (Unix timestamp) when the boost was removed
    /// </summary>
    [JsonPropertyName("remove_date")]
    [JsonRequired]
    public int RemoveDate { get; set; }

    /// <summary>
    /// Source of the removed boost
    /// </summary>
    [JsonPropertyName("source")]
    [JsonRequired]
    public ChatBoostSource Source { get; set; } = null!;
}
