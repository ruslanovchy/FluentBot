using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an incoming update. At most one of the optional fields can be present in any given
/// update.
/// </summary>
public class Update
{
    /// <summary>
    /// The update's unique identifier. Update identifiers start from a certain positive number and increase
    /// sequentially. This identifier becomes especially handy if you're using webhooks , since it allows you to
    /// ignore repeated updates or to restore the correct update sequence, should they get out of order. If there
    /// are no new updates for at least a week, then the identifier of the next update will be chosen randomly
    /// instead of sequentially.
    /// </summary>
    [JsonPropertyName("update_id")]
    [JsonRequired]
    public long UpdateId { get; set; }

    /// <summary>
    /// Optional. New incoming message of any kind - text, photo, sticker, etc.
    /// </summary>
    [JsonPropertyName("message")]
    public Message? Message { get; set; }

    /// <summary>
    /// Optional. New version of a message that is known to the bot and was edited. This update may at times be
    /// triggered by changes to message fields that are either unavailable or not actively used by your bot.
    /// </summary>
    [JsonPropertyName("edited_message")]
    public Message? EditedMessage { get; set; }

    /// <summary>
    /// Optional. New incoming channel post of any kind - text, photo, sticker, etc.
    /// </summary>
    [JsonPropertyName("channel_post")]
    public Message? ChannelPost { get; set; }

    /// <summary>
    /// Optional. New version of a channel post that is known to the bot and was edited. This update may at times
    /// be triggered by changes to message fields that are either unavailable or not actively used by your bot.
    /// </summary>
    [JsonPropertyName("edited_channel_post")]
    public Message? EditedChannelPost { get; set; }

    /// <summary>
    /// Optional. The bot was connected to or disconnected from a business account, or a user edited an existing
    /// connection with the bot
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
    public BusinessMessagesDeleted? DeletedBusinessMessages { get; set; }

    /// <summary>
    /// Optional. New guest message. The bot can use the field Message.guest_query_id and the method
    /// answerGuestQuery to send a message in response.
    /// </summary>
    [JsonPropertyName("guest_message")]
    public Message? GuestMessage { get; set; }

    /// <summary>
    /// Optional. A reaction to a message was changed by a user. The bot must be an administrator in the chat and
    /// must explicitly specify "message_reaction" in the list of allowed_updates to receive these updates. The
    /// update isn't received for reactions set by bots.
    /// </summary>
    [JsonPropertyName("message_reaction")]
    public MessageReactionUpdated? MessageReaction { get; set; }

    /// <summary>
    /// Optional. Reactions to a message with anonymous reactions were changed. The bot must be an administrator
    /// in the chat and must explicitly specify "message_reaction_count" in the list of allowed_updates to
    /// receive these updates. The updates are grouped and can be sent with a delay of up to a few minutes.
    /// </summary>
    [JsonPropertyName("message_reaction_count")]
    public MessageReactionCountUpdated? MessageReactionCount { get; set; }

    /// <summary>
    /// Optional. New incoming inline query
    /// </summary>
    [JsonPropertyName("inline_query")]
    public InlineQuery? InlineQuery { get; set; }

    /// <summary>
    /// Optional. The result of an inline query that was chosen by a user and sent to their chat partner. Please
    /// see our documentation on the feedback collecting for details on how to enable these updates for your bot.
    /// The updates can also be enabled using the parameter inline_feedback_share_denominator of the method
    /// setMySettings .
    /// </summary>
    [JsonPropertyName("chosen_inline_result")]
    public ChosenInlineResult? ChosenInlineResult { get; set; }

    /// <summary>
    /// Optional. New incoming callback query
    /// </summary>
    [JsonPropertyName("callback_query")]
    public CallbackQuery? CallbackQuery { get; set; }

    /// <summary>
    /// Optional. New incoming query from a widget in a message sent by the bot or via the bot
    /// </summary>
    [JsonPropertyName("widget_query")]
    public WidgetQuery? WidgetQuery { get; set; }

    /// <summary>
    /// Optional. New incoming query from a forwarded message with a shared widget
    /// </summary>
    [JsonPropertyName("shared_widget_query")]
    public SharedWidgetQuery? SharedWidgetQuery { get; set; }

    /// <summary>
    /// Optional. New incoming shipping query. Only for invoices with flexible price.
    /// </summary>
    [JsonPropertyName("shipping_query")]
    public ShippingQuery? ShippingQuery { get; set; }

    /// <summary>
    /// Optional. New incoming pre-checkout query. Contains full information about checkout.
    /// </summary>
    [JsonPropertyName("pre_checkout_query")]
    public PreCheckoutQuery? PreCheckoutQuery { get; set; }

    /// <summary>
    /// Optional. A user purchased paid media with a non-empty payload sent by the bot in a non-channel chat
    /// </summary>
    [JsonPropertyName("purchased_paid_media")]
    public PaidMediaPurchased? PurchasedPaidMedia { get; set; }

    /// <summary>
    /// Optional. New poll state. Bots receive only updates about manually stopped polls and polls which are sent
    /// by the bot.
    /// </summary>
    [JsonPropertyName("poll")]
    public Poll? Poll { get; set; }

    /// <summary>
    /// Optional. A user changed their answer in a non-anonymous poll. Bots receive new votes only in polls that
    /// were sent by the bot itself.
    /// </summary>
    [JsonPropertyName("poll_answer")]
    public PollAnswer? PollAnswer { get; set; }

    /// <summary>
    /// Optional. The bot's chat member status was updated in a chat. For private chats, this update is received
    /// only when the bot is blocked or unblocked by the user.
    /// </summary>
    [JsonPropertyName("my_chat_member")]
    public ChatMemberUpdated? MyChatMember { get; set; }

    /// <summary>
    /// Optional. A chat member's status was updated in a chat. The bot must be an administrator in the chat and
    /// must explicitly specify "chat_member" in the list of allowed_updates to receive these updates.
    /// </summary>
    [JsonPropertyName("chat_member")]
    public ChatMemberUpdated? ChatMember { get; set; }

    /// <summary>
    /// Optional. A request to join the chat has been sent. The bot must have the can_invite_users administrator
    /// right in the chat to receive these updates.
    /// </summary>
    [JsonPropertyName("chat_join_request")]
    public ChatJoinRequest? ChatJoinRequest { get; set; }

    /// <summary>
    /// Optional. A chat boost was added or changed. The bot must be an administrator in the chat to receive
    /// these updates.
    /// </summary>
    [JsonPropertyName("chat_boost")]
    public ChatBoostUpdated? ChatBoost { get; set; }

    /// <summary>
    /// Optional. A boost was removed from a chat. The bot must be an administrator in the chat to receive these
    /// updates.
    /// </summary>
    [JsonPropertyName("removed_chat_boost")]
    public ChatBoostRemoved? RemovedChatBoost { get; set; }

    /// <summary>
    /// Optional. A new bot was created to be managed by the bot, or the token or owner of a managed bot was
    /// changed
    /// </summary>
    [JsonPropertyName("managed_bot")]
    public ManagedBotUpdated? ManagedBot { get; set; }

    /// <summary>
    /// Optional. User payment subscription has changed
    /// </summary>
    [JsonPropertyName("subscription")]
    public BotSubscriptionUpdated? Subscription { get; set; }

    /// <summary>
    /// Optional. A user asked the bot to stop the generation of a message
    /// </summary>
    [JsonPropertyName("stopped_message_generation")]
    public MessageGenerationStopped? StoppedMessageGeneration { get; set; }
}
