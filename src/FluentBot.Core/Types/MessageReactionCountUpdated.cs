using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class MessageReactionCountUpdated
{
    /// <summary>
    /// The chat containing the message
    /// </summary>
    [JsonPropertyName("chat")]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Unique message identifier inside the chat
    /// </summary>
    [JsonPropertyName("message_id")]
    public int MessageId { get; set; }

    /// <summary>
    /// Date of the change in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    public int Date { get; set; }

    /// <summary>
    /// List of reactions that are present on the message
    /// </summary>
    [JsonPropertyName("reactions")]
    public IEnumerable<ReactionCount> Reactions { get; set; } = null!;
}
