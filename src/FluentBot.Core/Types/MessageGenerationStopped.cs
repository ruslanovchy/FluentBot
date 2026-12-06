using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes an update about a user stopping message generation.
/// </summary>
public class MessageGenerationStopped
{
    /// <summary>
    /// Chat in which the message is generated
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Optional. Unique identifier of the message thread in which the message is generated
    /// </summary>
    [JsonPropertyName("message_thread_id")]
    public int? MessageThreadId { get; set; }

    /// <summary>
    /// Unique identifier of the message draft which was stopped
    /// </summary>
    [JsonPropertyName("draft_id")]
    [JsonRequired]
    public long DraftId { get; set; }
}
