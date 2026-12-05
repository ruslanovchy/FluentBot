using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about checklist tasks marked as done or not done.
/// </summary>
public class ChecklistTasksDone
{
    /// <summary>
    /// Optional. Message containing the checklist whose tasks were marked as done or not done. Note that the
    /// Message object in this field will not contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("checklist_message")]
    public Message? ChecklistMessage { get; set; }

    /// <summary>
    /// Optional. Identifiers of the tasks that were marked as done
    /// </summary>
    [JsonPropertyName("marked_as_done_task_ids")]
    public IEnumerable<int>? MarkedAsDoneTaskIds { get; set; }

    /// <summary>
    /// Optional. Identifiers of the tasks that were marked as not done
    /// </summary>
    [JsonPropertyName("marked_as_not_done_task_ids")]
    public IEnumerable<int>? MarkedAsNotDoneTaskIds { get; set; }
}
