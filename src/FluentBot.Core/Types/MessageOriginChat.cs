using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The message was originally sent on behalf of a chat to a group chat.
/// </summary>
public class MessageOriginChat : MessageOrigin
{
    /// <summary>
    /// Type of the message origin, always “chat”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Date the message was sent originally in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Chat that sent the message originally
    /// </summary>
    [JsonPropertyName("sender_chat")]
    [JsonRequired]
    public Chat SenderChat { get; set; } = null!;

    /// <summary>
    /// Optional. For messages originally sent by an anonymous chat administrator, original message author
    /// signature
    /// </summary>
    [JsonPropertyName("author_signature")]
    public string? AuthorSignature { get; set; }
}
