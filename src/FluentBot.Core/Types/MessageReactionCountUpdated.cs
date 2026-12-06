using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents reaction changes on a message with anonymous reactions.
/// </summary>
public class MessageReactionCountUpdated
{
    /// <summary>
    /// The chat containing the message
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Unique message identifier inside the chat
    /// </summary>
    [JsonPropertyName("message_id")]
    [JsonRequired]
    public long MessageId { get; set; }

    /// <summary>
    /// Date of the change in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// List of reactions that are present on the message
    /// </summary>
    [JsonPropertyName("reactions")]
    [JsonRequired]
    public IEnumerable<ReactionCount> Reactions { get; set; } = [];
}
