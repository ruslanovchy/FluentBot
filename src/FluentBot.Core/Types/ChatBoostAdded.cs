using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about a user boosting a chat.
/// </summary>
public class ChatBoostAdded
{
    /// <summary>
    /// Number of boosts added by the user
    /// </summary>
    [JsonPropertyName("boost_count")]
    [JsonRequired]
    public int BoostCount { get; set; }
}
