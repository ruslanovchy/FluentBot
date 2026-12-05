using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object is received when messages are deleted from a connected business account.
/// </summary>
public class BusinessMessagesDeleted
{
    /// <summary>
    /// Unique identifier of the business connection
    /// </summary>
    [JsonPropertyName("business_connection_id")]
    [JsonRequired]
    public string BusinessConnectionId { get; set; } = null!;

    /// <summary>
    /// Information about a chat in the business account. The bot may not have access to the chat or the
    /// corresponding user.
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// The list of identifiers of deleted messages in the chat of the business account
    /// </summary>
    [JsonPropertyName("message_ids")]
    [JsonRequired]
    public IEnumerable<int> MessageIds { get; set; } = [];
}
