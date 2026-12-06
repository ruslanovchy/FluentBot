using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a task in a checklist.
/// </summary>
public class ChecklistTask
{
    /// <summary>
    /// Unique identifier of the task
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public long Id { get; set; }

    /// <summary>
    /// Text of the task
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public string Text { get; set; } = null!;

    /// <summary>
    /// Optional. Special entities that appear in the task text
    /// </summary>
    [JsonPropertyName("text_entities")]
    public IEnumerable<MessageEntity>? TextEntities { get; set; }

    /// <summary>
    /// Optional. User that completed the task; omitted if the task wasn't completed by a user
    /// </summary>
    [JsonPropertyName("completed_by_user")]
    public User? CompletedByUser { get; set; }

    /// <summary>
    /// Optional. Chat that completed the task; omitted if the task wasn't completed by a chat
    /// </summary>
    [JsonPropertyName("completed_by_chat")]
    public Chat? CompletedByChat { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the task was completed; 0 if the task wasn't completed
    /// </summary>
    [JsonPropertyName("completion_date")]
    public int? CompletionDate { get; set; }
}
