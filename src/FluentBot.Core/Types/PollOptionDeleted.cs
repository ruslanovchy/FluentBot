using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about an option deleted from a poll.
/// </summary>
public class PollOptionDeleted
{
    /// <summary>
    /// Optional. Message containing the poll from which the option was deleted, if known. Note that the Message
    /// object in this field will not contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("poll_message")]
    [JsonConverter(typeof(MaybeInaccessibleMessageConverter))]
    public MaybeInaccessibleMessage? PollMessage { get; set; }

    /// <summary>
    /// Unique identifier of the deleted option
    /// </summary>
    [JsonPropertyName("option_persistent_id")]
    [JsonRequired]
    public string OptionPersistentId { get; set; } = null!;

    /// <summary>
    /// Option text
    /// </summary>
    [JsonPropertyName("option_text")]
    [JsonRequired]
    public string OptionText { get; set; } = null!;

    /// <summary>
    /// Optional. Special entities that appear in the option_text
    /// </summary>
    [JsonPropertyName("option_text_entities")]
    public IEnumerable<MessageEntity>? OptionTextEntities { get; set; }
}
