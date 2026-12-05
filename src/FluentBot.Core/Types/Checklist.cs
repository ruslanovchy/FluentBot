using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a checklist.
/// </summary>
public class Checklist
{
    /// <summary>
    /// Title of the checklist
    /// </summary>
    [JsonPropertyName("title")]
    [JsonRequired]
    public string Title { get; set; } = null!;

    /// <summary>
    /// Optional. Special entities that appear in the checklist title
    /// </summary>
    [JsonPropertyName("title_entities")]
    public IEnumerable<MessageEntity>? TitleEntities { get; set; }

    /// <summary>
    /// List of tasks in the checklist
    /// </summary>
    [JsonPropertyName("tasks")]
    [JsonRequired]
    public IEnumerable<ChecklistTask> Tasks { get; set; } = [];

    /// <summary>
    /// Optional. True , if users other than the creator of the list can add tasks to the list
    /// </summary>
    [JsonPropertyName("others_can_add_tasks")]
    public bool? OthersCanAddTasks { get; set; }

    /// <summary>
    /// Optional. True , if users other than the creator of the list can mark tasks as done or not done
    /// </summary>
    [JsonPropertyName("others_can_mark_tasks_as_done")]
    public bool? OthersCanMarkTasksAsDone { get; set; }
}
