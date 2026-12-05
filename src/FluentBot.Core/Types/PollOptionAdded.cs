using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about an option added to a poll.
/// </summary>
public class PollOptionAdded
{
    /// <summary>
    /// Optional. Message containing the poll to which the option was added, if known. Note that the Message
    /// object in this field will not contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("poll_message")]
    [JsonConverter(typeof(MaybeInaccessibleMessageConverter))]
    public MaybeInaccessibleMessage? PollMessage { get; set; }

    /// <summary>
    /// Unique identifier of the added option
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
