using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about one answer option in a poll.
/// </summary>
public class PollOption
{
    /// <summary>
    /// Unique identifier of the option, persistent on option addition and deletion
    /// </summary>
    [JsonPropertyName("persistent_id")]
    [JsonRequired]
    public string PersistentId { get; set; } = null!;

    /// <summary>
    /// Option text, 1-100 characters
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public string Text { get; set; } = null!;

    /// <summary>
    /// Optional. Special entities that appear in the option text . Currently, only custom emoji entities are
    /// allowed in poll option texts
    /// </summary>
    [JsonPropertyName("text_entities")]
    public IEnumerable<MessageEntity>? TextEntities { get; set; }

    /// <summary>
    /// Optional. Media added to the poll option
    /// </summary>
    [JsonPropertyName("media")]
    public PollMedia? Media { get; set; }

    /// <summary>
    /// Number of users who voted for this option; may be 0 if unknown
    /// </summary>
    [JsonPropertyName("voter_count")]
    [JsonRequired]
    public int VoterCount { get; set; }

    /// <summary>
    /// Optional. User who added the option; omitted if the option wasn't added by a user after poll creation
    /// </summary>
    [JsonPropertyName("added_by_user")]
    public User? AddedByUser { get; set; }

    /// <summary>
    /// Optional. Chat that added the option; omitted if the option wasn't added by a chat after poll creation
    /// </summary>
    [JsonPropertyName("added_by_chat")]
    public Chat? AddedByChat { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the option was added; omitted if the option existed in the
    /// original poll
    /// </summary>
    [JsonPropertyName("addition_date")]
    public int? AdditionDate { get; set; }
}
