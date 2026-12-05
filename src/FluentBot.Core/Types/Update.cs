using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class Update
{
    /// <summary>
    /// The update's unique identifier. Update identifiers start from a certain positive number and increase sequentially. 
    /// This identifier becomes especially handy if you're using webhooks, 
    /// since it allows you to ignore repeated updates or to restore the correct update sequence, should they get out of order. 
    /// If there are no new updates for at least a week, then the identifier of the next update will be chosen randomly instead of sequentially.
    /// </summary>
    [JsonPropertyName("update_id")]
    public int UpdateId { get; set; }

    /// <summary>
    /// Optional. New incoming message of any kind - text, photo, sticker, etc.
    /// </summary>
    [JsonPropertyName("message")]
    public Message? Message { get; set; }

    /// <summary>
    /// Optional. New version of a message that is known to the bot and was edited. 
    /// This update may at times be triggered by changes to message fields that are either unavailable or not actively used by your bot.
    /// </summary>
    [JsonPropertyName("edited_message")]
    public Message? EditedMessage { get; set; }

    /// <summary>
    /// Optional. New incoming channel post of any kind - text, photo, sticker, etc.
    /// </summary>
    [JsonPropertyName("channel_post")]
    public Message? ChannelPost { get; set; }

    /// <summary>
    /// Optional. The bot was connected to or disconnected from a business account, 
    /// or a user edited an existing connection with the bot
    /// </summary>
    [JsonPropertyName("business_connection")]
    public BusinessConnection? BusinessConnection { get; set; }

    /// <summary>
    /// Optional. New message from a connected business account
    /// </summary>
    [JsonPropertyName("business_message")]
    public Message? BusinessMessage { get; set; }

    /// <summary>
    /// Optional. New version of a message from a connected business account
    /// </summary>
    [JsonPropertyName("edited_business_message")]
    public Message? EditedBusinessMessage { get; set; }

    /// <summary>
    /// Optional. Messages were deleted from a connected business account
    /// </summary>
    [JsonPropertyName("deleted_business_messages")]
    public BusinessMessagesDeleted? BusinessMessagesDeleted { get; set; }

    /// <summary>
    /// Optional. New guest message. The bot can use the field 
    /// Message.guest_query_id and the method answerGuestQuery to send a message in response.
    /// </summary>
    [JsonPropertyName("guest_message")]
    public Message? GuestMessage { get; set; }

    /// <summary>
    /// Optional. A reaction to a message was changed by a user. 
    /// The bot must be an administrator in the chat and must explicitly specify "message_reaction" in the list of allowed_updates to receive these updates. 
    /// The update isn't received for reactions set by bots.
    /// </summary>
    [JsonPropertyName("message_reaction")]
    public MessageReactionUpdated? MessageReactionUpdated { get; set; }

    /// <summary>
    /// Optional. Reactions to a message with anonymous reactions were changed. 
    /// The bot must be an administrator in the chat and must explicitly specify "message_reaction_count" 
    /// in the list of allowed_updates to receive these updates. The updates are grouped and can be sent with a delay of up to a few minutes.
    /// </summary>
    [JsonPropertyName("message_reaction_count")]
    public MessageReactionCountUpdated? MessageReactionCountUpdated { get; set; }

    /// <summary>
    /// Optional. New incoming inline query
    /// </summary>
    [JsonPropertyName("inline_query")]
    public InlineQuery? InlineQuery { get; set; }

    /// <summary>
    /// Optional. The result of an inline query that was chosen by a user and sent to their chat partner. 
    /// Please see our documentation on the feedback collecting for details on how to enable these updates for your bot. 
    /// The updates can also be enabled using the parameter inline_feedback_share_denominator of the method setMySettings.
    /// </summary>
    [JsonPropertyName("chosen_inline_result")]
    public ChosenInlineResult? ChosenInline { get; set; }

    /// <summary>
    /// Optional. New incoming callback query
    /// </summary>
    [JsonPropertyName("callback_query")]
    public CallbackQuery? CallbackQuery { get; set; }
}
