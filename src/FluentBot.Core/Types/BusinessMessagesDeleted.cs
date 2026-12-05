using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class BusinessMessagesDeleted
{
    /// <summary>
    /// Unique identifier of the business connection
    /// </summary>
    [JsonPropertyName("business_connection_id")]
    public string BusinessConnectionId { get; set; } = string.Empty;

    /// <summary>
    /// Information about a chat in the business account. 
    /// The bot may not have access to the chat or the corresponding user.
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
