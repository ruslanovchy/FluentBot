using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a change of a reaction on a message performed by a user.
/// </summary>
public class MessageReactionUpdated
{
    /// <summary>
    /// The chat containing the message the user reacted to
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Unique identifier of the message inside the chat
    /// </summary>
    [JsonPropertyName("message_id")]
    [JsonRequired]
    public long MessageId { get; set; }

    /// <summary>
    /// Optional. The user that changed the reaction, if the user isn't anonymous
    /// </summary>
    [JsonPropertyName("user")]
    public User? User { get; set; }

    /// <summary>
    /// Optional. The chat on behalf of which the reaction was changed, if the user is anonymous
    /// </summary>
    [JsonPropertyName("actor_chat")]
    public Chat? ActorChat { get; set; }

    /// <summary>
    /// Date of the change in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Previous list of reaction types that were set by the user
    /// </summary>
    [JsonPropertyName("old_reaction")]
    [JsonRequired]
    public IEnumerable<ReactionType> OldReaction { get; set; } = [];

    /// <summary>
    /// New list of reaction types that have been set by the user
    /// </summary>
    [JsonPropertyName("new_reaction")]
    [JsonRequired]
    public IEnumerable<ReactionType> NewReaction { get; set; } = [];
}
