using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The message was originally sent to a channel chat.
/// </summary>
public class MessageOriginChannel : MessageOrigin
{
    [JsonIgnore]
    public override MessageOriginType Type => MessageOriginType.Channel;

    /// <summary>
    /// Date the message was sent originally in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Channel chat to which the message was originally sent
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Unique message identifier inside the chat
    /// </summary>
    [JsonPropertyName("message_id")]
    [JsonRequired]
    public long MessageId { get; set; }

    /// <summary>
    /// Optional. Signature of the original post author
    /// </summary>
    [JsonPropertyName("author_signature")]
    public string? AuthorSignature { get; set; }
}
