using FluentBot.Core.Types;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Requests;

public class SendMessageRequest : RequestBase
{
    public override HttpMethod Method => HttpMethod.Post;

    public override string MethodName => "sendMessage";

    /// <summary>
    /// Unique identifier of the business connection on behalf of which the message will be sent
    /// </summary>
    [JsonPropertyName("business_connection_id")]
    public string? BusinessConnectionId { get; set; }

    /// <summary>
    /// Unique identifier for the target chat or username of the target bot, supergroup, or channel in the format @username; required unless the message is sent as an ephemeral reply to a callback query
    /// </summary>
    [JsonPropertyName("chat_id")]
    public long? ChatId { get; set; }

    /// <summary>
    /// Unique identifier for the target message thread (topic) of a forum; for forum supergroups and private chats of bots with forum topic mode enabled only
    /// </summary>
    [JsonPropertyName("message_thread_id")]
    public long? MessageThreadId { get; set; }

    /// <summary>
    /// Identifier of the direct messages topic to which the message will be sent; required if the message is sent to a direct messages chat
    /// </summary>
    [JsonPropertyName("direct_messages_topic_id")]
    public long? DirectMessagesTopicId { get; set; }

    /// <summary>
    /// A JSON-serialized object containing the parameters of the ephemeral message to send
    /// </summary>
    [JsonPropertyName("ephemeral_message_parameters")]
    public required EphemeralMessageParameters EphemeralMessageParameters { get; set; }

    /// <summary>
    /// Text of the message to be sent, 1-4096 characters after entities parsing
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public string Text { get; set; } = null!;

    /// <summary>
    /// Mode for parsing entities in the message text. 
    /// See formatting options for more details.
    /// </summary>
    [JsonPropertyName("parse_mode")]
    public string ParseMode { get; set; } = string.Empty;

    /// <summary>
    /// A JSON-serialized list of special entities that appear in message text, which can be specified instead of parse_mode
    /// </summary>
    [JsonPropertyName("entities")]
    public IEnumerable<MessageEntity> Entities { get; set; } = [];

    /// <summary>
    /// Link preview generation options for the message
    /// </summary>
    [JsonPropertyName("link_preview_options")]
    public required LinkPreviewOptions LinkPreviewOptions { get; set; }

    /// <summary>
    /// Sends the message silently. 
    /// Users will receive a notification with no sound.
    /// </summary>
    [JsonPropertyName("disable_notification")]
    public bool DisableNotification { get; set; }

    /// <summary>
    /// Protects the contents of the sent message from forwarding and saving
    /// </summary>
    [JsonPropertyName("protect_content")]
    public bool ProtectContent { get; set; }

    /// <summary>
    /// Pass True to allow up to 1000 messages per second, ignoring broadcasting limits for a fee of 0.1 
    /// Telegram Stars per message. The relevant Stars will be withdrawn from the bot's balance.
    /// </summary>
    [JsonPropertyName("allow_paid_broadcast")]
    public string AllowPaidBroadcast { get; set; } = string.Empty;

    /// <summary>
    /// Unique identifier of the message effect to be added to the message; for private chats only
    /// </summary>
    [JsonPropertyName("message_effect_id")]
    public string MessageEffectId { get; set; } = string.Empty;

    /// <summary>
    /// A JSON-serialized object containing the parameters of the suggested post to send; 
    /// for direct messages chats only. If the message is sent as a reply to another suggested post, 
    /// then that suggested post is automatically declined.
    /// </summary>
    [JsonPropertyName("suggested_post_parameters")]
    public required SuggestedPostParameters SuggestedPostParameters { get; set; }

    /// <summary>
    /// Description of the message to reply to
    /// </summary>
    [JsonPropertyName("reply_parameters")]
    public required ReplyParameters ReplyParameters { get; set; }

    /// <summary>
    /// Additional interface options. 
    /// A JSON-serialized object for an inline keyboard, custom reply keyboard, instructions to remove a reply keyboard or to force a reply from the user.
    /// </summary>
    [JsonPropertyName("reply_markup")]
    public required ReplyKeyboardMarkup ReplyMarkup { get; set; }
}
