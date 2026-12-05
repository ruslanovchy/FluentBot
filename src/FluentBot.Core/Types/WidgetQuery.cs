using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class WidgetQuery
{
    /// <summary>
    /// Unique identifier for this query
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Sender
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Optional. Chat with the message containing the widget; 
    /// omitted if the widget is in an inline message
    /// </summary>
    [JsonPropertyName("chat")]
    public Chat? Chat { get; set; }

    /// <summary>
    /// Optional. Identifier of the message containing the widget; 
    /// omitted if the widget is in an inline message
    /// </summary>
    [JsonPropertyName("message_id")]
    public int MessageId { get; set; }

    /// <summary>
    /// Optional. Identifier of the inline message containing the widget
    /// </summary>
    [JsonPropertyName("inline_message_id")]
    public string? InlineMessageId { get; set; }

    /// <summary>
    /// Global identifier, uniquely corresponding to the chat to which the message with the widget was sent
    /// </summary>
    [JsonPropertyName("chat_instance")]
    public string? ChatInstance { get; set; }

    /// <summary>
    /// Optional. For widgets in inline messages, type of the chat to which the message was sent. 
    /// Can be either “sender” for a private chat with the inline query sender, “private”, “group”, “supergroup”, or “channel”.
    /// </summary>
    [JsonPropertyName("chat_type")]
    public string? ChatType { get; set; }

    public int MyProperty { get; set; }
}
