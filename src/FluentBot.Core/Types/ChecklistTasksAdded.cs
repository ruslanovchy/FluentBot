using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about tasks added to a checklist.
/// </summary>
public class ChecklistTasksAdded
{
    /// <summary>
    /// Optional. Message containing the checklist to which the tasks were added. Note that the Message object in
    /// this field will not contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("checklist_message")]
    public Message? ChecklistMessage { get; set; }

    /// <summary>
    /// List of tasks added to the checklist
    /// </summary>
    [JsonPropertyName("tasks")]
    [JsonRequired]
    public IEnumerable<ChecklistTask> Tasks { get; set; } = [];
}
