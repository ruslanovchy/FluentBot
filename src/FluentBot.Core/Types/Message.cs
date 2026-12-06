using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a message.
/// </summary>
public class Message : MaybeInaccessibleMessage
{
    /// <summary>
    /// Unique message identifier inside this chat; 0 for ephemeral messages. In specific instances (e.g., a
    /// message containing a video sent to a big chat), the server might automatically schedule a message instead
    /// of sending it immediately. In such cases, this field will be 0 and the relevant message will be unusable
    /// until it is actually sent.
    /// </summary>
    [JsonPropertyName("message_id")]
    [JsonRequired]
    public long MessageId { get; set; }

    /// <summary>
    /// Optional. Unique identifier of a message thread or forum topic to which the message belongs; for
    /// supergroups and private chats only
    /// </summary>
    [JsonPropertyName("message_thread_id")]
    public int? MessageThreadId { get; set; }

    /// <summary>
    /// Optional. Information about the direct messages chat topic that contains the message
    /// </summary>
    [JsonPropertyName("direct_messages_topic")]
    public DirectMessagesTopic? DirectMessagesTopic { get; set; }

    /// <summary>
    /// Optional. Sender of the message; may be empty for messages sent to channels. For backward compatibility,
    /// if the message was sent on behalf of a chat, the field contains a fake sender user in non-channel chats.
    /// </summary>
    [JsonPropertyName("from")]
    public User? From { get; set; }

    /// <summary>
    /// Optional. Sender of the message when sent on behalf of a chat. For example, the supergroup itself for
    /// messages sent by its anonymous administrators or a linked channel for messages automatically forwarded to
    /// the channel's discussion group. For backward compatibility, if the message was sent on behalf of a chat,
    /// the field from contains a fake sender user in non-channel chats.
    /// </summary>
    [JsonPropertyName("sender_chat")]
    public Chat? SenderChat { get; set; }

    /// <summary>
    /// Optional. If the sender of the message boosted the chat, the number of boosts added by the user
    /// </summary>
    [JsonPropertyName("sender_boost_count")]
    public int? SenderBoostCount { get; set; }

    /// <summary>
    /// Optional. The bot that actually sent the message on behalf of the business account. Available only for
    /// outgoing messages sent on behalf of the connected business account.
    /// </summary>
    [JsonPropertyName("sender_business_bot")]
    public User? SenderBusinessBot { get; set; }

    /// <summary>
    /// Optional. Tag or custom title of the sender of the message; for supergroups only
    /// </summary>
    [JsonPropertyName("sender_tag")]
    public string? SenderTag { get; set; }

    /// <summary>
    /// Optional. For ephemeral messages, the user who received the message
    /// </summary>
    [JsonPropertyName("receiver_user")]
    public User? ReceiverUser { get; set; }

    /// <summary>
    /// Optional. For ephemeral messages, identifier of the ephemeral message inside this chat. The identifier
    /// may be reused for another ephemeral message after the message is deleted or expires.
    /// </summary>
    [JsonPropertyName("ephemeral_message_id")]
    public int? EphemeralMessageId { get; set; }

    /// <summary>
    /// Date the message was sent in Unix time. It is always a positive number, representing a valid date.
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Optional. The unique identifier for the guest query. Use this identifier with the method answerGuestQuery
    /// to send a response message. If non-empty, the message belongs to the chat where the guest bot was
    /// summoned, which may not coincide with other existing bot chats sharing the same identifier.
    /// </summary>
    [JsonPropertyName("guest_query_id")]
    public string? GuestQueryId { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the business connection from which the message was received. If non-empty,
    /// the message belongs to a chat of the corresponding business account that is independent from any
    /// potential bot chat which might share the same identifier.
    /// </summary>
    [JsonPropertyName("business_connection_id")]
    public string? BusinessConnectionId { get; set; }

    /// <summary>
    /// Chat the message belongs to
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Optional. Information about the original message for forwarded messages
    /// </summary>
    [JsonPropertyName("forward_origin")]
    public MessageOrigin? ForwardOrigin { get; set; }

    /// <summary>
    /// Optional. True , if the message is sent to a topic in a forum supergroup or a private chat with the bot
    /// </summary>
    [JsonPropertyName("is_topic_message")]
    public bool? IsTopicMessage { get; set; }

    /// <summary>
    /// Optional. True , if the message is a channel post that was automatically forwarded to the connected
    /// discussion group
    /// </summary>
    [JsonPropertyName("is_automatic_forward")]
    public bool? IsAutomaticForward { get; set; }

    /// <summary>
    /// Optional. For replies in the same chat and message thread, the original message. Note that the Message
    /// object in this field will not contain further reply_to_message fields even if it itself is a reply. If
    /// the message is a reply to an ephemeral message, then this field may be omitted.
    /// </summary>
    [JsonPropertyName("reply_to_message")]
    public Message? ReplyToMessage { get; set; }

    /// <summary>
    /// Optional. Information about the message that is being replied to, which may come from another chat or
    /// forum topic
    /// </summary>
    [JsonPropertyName("external_reply")]
    public ExternalReplyInfo? ExternalReply { get; set; }

    /// <summary>
    /// Optional. For replies that quote part of the original message, the quoted part of the message
    /// </summary>
    [JsonPropertyName("quote")]
    public TextQuote? Quote { get; set; }

    /// <summary>
    /// Optional. For replies to a story, the original story
    /// </summary>
    [JsonPropertyName("reply_to_story")]
    public Story? ReplyToStory { get; set; }

    /// <summary>
    /// Optional. Identifier of the specific checklist task that is being replied to
    /// </summary>
    [JsonPropertyName("reply_to_checklist_task_id")]
    public int? ReplyToChecklistTaskId { get; set; }

    /// <summary>
    /// Optional. Persistent identifier of the specific poll option that is being replied to
    /// </summary>
    [JsonPropertyName("reply_to_poll_option_id")]
    public string? ReplyToPollOptionId { get; set; }

    /// <summary>
    /// Optional. Bot through which the message was sent
    /// </summary>
    [JsonPropertyName("via_bot")]
    public User? ViaBot { get; set; }

    /// <summary>
    /// Optional. For a message sent by a guest bot, this is the user whose original message triggered the bot's
    /// response
    /// </summary>
    [JsonPropertyName("guest_bot_caller_user")]
    public User? GuestBotCallerUser { get; set; }

    /// <summary>
    /// Optional. For a message sent by a guest bot, this is the chat whose original message triggered the bot's
    /// response
    /// </summary>
    [JsonPropertyName("guest_bot_caller_chat")]
    public Chat? GuestBotCallerChat { get; set; }

    /// <summary>
    /// Optional. Date the message was last edited in Unix time
    /// </summary>
    [JsonPropertyName("edit_date")]
    public int? EditDate { get; set; }

    /// <summary>
    /// Optional. True , if the message can't be forwarded
    /// </summary>
    [JsonPropertyName("has_protected_content")]
    public bool? HasProtectedContent { get; set; }

    /// <summary>
    /// Optional. True , if the message was sent by an implicit action, for example, as an away or a greeting
    /// business message, or as a scheduled message
    /// </summary>
    [JsonPropertyName("is_from_offline")]
    public bool? IsFromOffline { get; set; }

    /// <summary>
    /// Optional. True , if the message is a paid post. Note that such posts must not be deleted for 24 hours to
    /// receive the payment and can't be edited.
    /// </summary>
    [JsonPropertyName("is_paid_post")]
    public bool? IsPaidPost { get; set; }

    /// <summary>
    /// Optional. The unique identifier inside this chat of a media message group this message belongs to
    /// </summary>
    [JsonPropertyName("media_group_id")]
    public string? MediaGroupId { get; set; }

    /// <summary>
    /// Optional. Signature of the post author for messages in channels, or the custom title of an anonymous
    /// group administrator
    /// </summary>
    [JsonPropertyName("author_signature")]
    public string? AuthorSignature { get; set; }

    /// <summary>
    /// Optional. The number of Telegram Stars that were paid by the sender of the message to send it
    /// </summary>
    [JsonPropertyName("paid_star_count")]
    public int? PaidStarCount { get; set; }

    /// <summary>
    /// Optional. For text messages, the actual UTF-8 text of the message
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Optional. For text messages, special entities like usernames, URLs, bot commands, etc. that appear in the
    /// text
    /// </summary>
    [JsonPropertyName("entities")]
    public IEnumerable<MessageEntity>? Entities { get; set; }

    /// <summary>
    /// Optional. Options used for link preview generation for the message, if it is a text message and link
    /// preview options were changed
    /// </summary>
    [JsonPropertyName("link_preview_options")]
    public LinkPreviewOptions? LinkPreviewOptions { get; set; }

    /// <summary>
    /// Optional. Information about suggested post parameters if the message is a suggested post in a channel
    /// direct messages chat. If the message is an approved or declined suggested post, then it can't be edited.
    /// </summary>
    [JsonPropertyName("suggested_post_info")]
    public SuggestedPostInfo? SuggestedPostInfo { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the message effect added to the message
    /// </summary>
    [JsonPropertyName("effect_id")]
    public string? EffectId { get; set; }

    /// <summary>
    /// Optional. Message is a rich formatted message
    /// </summary>
    [JsonPropertyName("rich_message")]
    public RichMessage? RichMessage { get; set; }

    /// <summary>
    /// Optional. Message is an animation, information about the animation. For backward compatibility, when this
    /// field is set, the document field will also be set.
    /// </summary>
    [JsonPropertyName("animation")]
    public Animation? Animation { get; set; }

    /// <summary>
    /// Optional. Message is an audio file, information about the file
    /// </summary>
    [JsonPropertyName("audio")]
    public Audio? Audio { get; set; }

    /// <summary>
    /// Optional. Message is a general file, information about the file
    /// </summary>
    [JsonPropertyName("document")]
    public Document? Document { get; set; }

    /// <summary>
    /// Optional. Message is a live photo, information about the live photo. For backward compatibility, when
    /// this field is set, the photo field will also be set.
    /// </summary>
    [JsonPropertyName("live_photo")]
    public LivePhoto? LivePhoto { get; set; }

    /// <summary>
    /// Optional. Message contains paid media; information about the paid media
    /// </summary>
    [JsonPropertyName("paid_media")]
    public PaidMediaInfo? PaidMedia { get; set; }

    /// <summary>
    /// Optional. Message is a photo, available sizes of the photo
    /// </summary>
    [JsonPropertyName("photo")]
    public IEnumerable<PhotoSize>? Photo { get; set; }

    /// <summary>
    /// Optional. Message is a sticker, information about the sticker
    /// </summary>
    [JsonPropertyName("sticker")]
    public Sticker? Sticker { get; set; }

    /// <summary>
    /// Optional. Message is a forwarded story
    /// </summary>
    [JsonPropertyName("story")]
    public Story? Story { get; set; }

    /// <summary>
    /// Optional. Message is a video, information about the video
    /// </summary>
    [JsonPropertyName("video")]
    public Video? Video { get; set; }

    /// <summary>
    /// Optional. Message is a video note , information about the video message
    /// </summary>
    [JsonPropertyName("video_note")]
    public VideoNote? VideoNote { get; set; }

    /// <summary>
    /// Optional. Message is a voice message, information about the file
    /// </summary>
    [JsonPropertyName("voice")]
    public Voice? Voice { get; set; }

    /// <summary>
    /// Optional. Message is an HTML widget, information about the widget
    /// </summary>
    [JsonPropertyName("widget")]
    public Widget? Widget { get; set; }

    /// <summary>
    /// Optional. Caption for the animation, audio, document, live photo, paid media, photo, video, voice, or
    /// widget
    /// </summary>
    [JsonPropertyName("caption")]
    public string? Caption { get; set; }

    /// <summary>
    /// Optional. For messages with a caption, special entities like usernames, URLs, bot commands, etc. that
    /// appear in the caption
    /// </summary>
    [JsonPropertyName("caption_entities")]
    public IEnumerable<MessageEntity>? CaptionEntities { get; set; }

    /// <summary>
    /// Optional. True , if the caption must be shown above the message media or the widget
    /// </summary>
    [JsonPropertyName("show_caption_above_media")]
    public bool? ShowCaptionAboveMedia { get; set; }

    /// <summary>
    /// Optional. True , if the message media is covered by a spoiler animation
    /// </summary>
    [JsonPropertyName("has_media_spoiler")]
    public bool? HasMediaSpoiler { get; set; }

    /// <summary>
    /// Optional. Message is a checklist
    /// </summary>
    [JsonPropertyName("checklist")]
    public Checklist? Checklist { get; set; }

    /// <summary>
    /// Optional. Message is a shared contact, information about the contact
    /// </summary>
    [JsonPropertyName("contact")]
    public Contact? Contact { get; set; }

    /// <summary>
    /// Optional. Message is a dice with random value
    /// </summary>
    [JsonPropertyName("dice")]
    public Dice? Dice { get; set; }

    /// <summary>
    /// Optional. Message is a game, information about the game. More about games »
    /// </summary>
    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    /// <summary>
    /// Optional. Message is a native poll, information about the poll
    /// </summary>
    [JsonPropertyName("poll")]
    public Poll? Poll { get; set; }

    /// <summary>
    /// Optional. Message is a venue, information about the venue. For backward compatibility, when this field is
    /// set, the location field will also be set.
    /// </summary>
    [JsonPropertyName("venue")]
    public Venue? Venue { get; set; }

    /// <summary>
    /// Optional. Message is a shared location, information about the location
    /// </summary>
    [JsonPropertyName("location")]
    public Location? Location { get; set; }

    /// <summary>
    /// Optional. New members that were added to the group or supergroup and information about them (the bot
    /// itself may be one of these members)
    /// </summary>
    [JsonPropertyName("new_chat_members")]
    public IEnumerable<User>? NewChatMembers { get; set; }

    /// <summary>
    /// Optional. A member was removed from the group, information about them (this member may be the bot itself)
    /// </summary>
    [JsonPropertyName("left_chat_member")]
    public User? LeftChatMember { get; set; }

    /// <summary>
    /// Optional. Service message: chat owner has left
    /// </summary>
    [JsonPropertyName("chat_owner_left")]
    public ChatOwnerLeft? ChatOwnerLeft { get; set; }

    /// <summary>
    /// Optional. Service message: chat owner has changed
    /// </summary>
    [JsonPropertyName("chat_owner_changed")]
    public ChatOwnerChanged? ChatOwnerChanged { get; set; }

    /// <summary>
    /// Optional. A chat title was changed to this value
    /// </summary>
    [JsonPropertyName("new_chat_title")]
    public string? NewChatTitle { get; set; }

    /// <summary>
    /// Optional. A chat photo was changed to this value
    /// </summary>
    [JsonPropertyName("new_chat_photo")]
    public IEnumerable<PhotoSize>? NewChatPhoto { get; set; }

    /// <summary>
    /// Optional. Service message: the chat photo was deleted
    /// </summary>
    [JsonPropertyName("delete_chat_photo")]
    public bool? DeleteChatPhoto { get; set; }

    /// <summary>
    /// Optional. Service message: the group has been created
    /// </summary>
    [JsonPropertyName("group_chat_created")]
    public bool? GroupChatCreated { get; set; }

    /// <summary>
    /// Optional. Service message: the supergroup has been created. This field can't be received in a message
    /// coming through updates, because a bot can't be a member of a supergroup when it is created. It can only
    /// be found in reply_to_message if someone replies to the very first message in a directly created
    /// supergroup.
    /// </summary>
    [JsonPropertyName("supergroup_chat_created")]
    public bool? SupergroupChatCreated { get; set; }

    /// <summary>
    /// Optional. Service message: the channel has been created. This field can't be received in a message coming
    /// through updates, because a bot can't be a member of a channel when it is created. It can only be found in
    /// reply_to_message if someone replies to the very first message in a channel.
    /// </summary>
    [JsonPropertyName("channel_chat_created")]
    public bool? ChannelChatCreated { get; set; }

    /// <summary>
    /// Optional. Service message: auto-delete timer settings changed in the chat
    /// </summary>
    [JsonPropertyName("message_auto_delete_timer_changed")]
    public MessageAutoDeleteTimerChanged? MessageAutoDeleteTimerChanged { get; set; }

    /// <summary>
    /// Optional. The group has been migrated to a supergroup with the specified identifier. This number may have
    /// more than 32 significant bits and some programming languages may have difficulty/silent defects in
    /// interpreting it. But it has at most 52 significant bits, so a signed 64-bit integer or double-precision
    /// float type is safe for storing this identifier.
    /// </summary>
    [JsonPropertyName("migrate_to_chat_id")]
    public long? MigrateToChatId { get; set; }

    /// <summary>
    /// Optional. The supergroup has been migrated from a group with the specified identifier. This number may
    /// have more than 32 significant bits and some programming languages may have difficulty/silent defects in
    /// interpreting it. But it has at most 52 significant bits, so a signed 64-bit integer or double-precision
    /// float type is safe for storing this identifier.
    /// </summary>
    [JsonPropertyName("migrate_from_chat_id")]
    public long? MigrateFromChatId { get; set; }

    /// <summary>
    /// Optional. Specified message was pinned. Note that the Message object in this field will not contain
    /// further reply_to_message fields even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("pinned_message")]
    [JsonConverter(typeof(MaybeInaccessibleMessageConverter))]
    public MaybeInaccessibleMessage? PinnedMessage { get; set; }

    /// <summary>
    /// Optional. Message is an invoice for a payment , information about the invoice. More about payments »
    /// </summary>
    [JsonPropertyName("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>
    /// Optional. Message is a service message about a successful payment, information about the payment. More
    /// about payments »
    /// </summary>
    [JsonPropertyName("successful_payment")]
    public SuccessfulPayment? SuccessfulPayment { get; set; }

    /// <summary>
    /// Optional. Message is a service message about a refunded payment, information about the payment. More
    /// about payments »
    /// </summary>
    [JsonPropertyName("refunded_payment")]
    public RefundedPayment? RefundedPayment { get; set; }

    /// <summary>
    /// Optional. Service message: users were shared with the bot
    /// </summary>
    [JsonPropertyName("users_shared")]
    public UsersShared? UsersShared { get; set; }

    /// <summary>
    /// Optional. Service message: a chat was shared with the bot
    /// </summary>
    [JsonPropertyName("chat_shared")]
    public ChatShared? ChatShared { get; set; }

    /// <summary>
    /// Optional. Service message: a regular gift was sent or received
    /// </summary>
    [JsonPropertyName("gift")]
    public GiftInfo? Gift { get; set; }

    /// <summary>
    /// Optional. Service message: a unique gift was sent or received
    /// </summary>
    [JsonPropertyName("unique_gift")]
    public UniqueGiftInfo? UniqueGift { get; set; }

    /// <summary>
    /// Optional. Service message: upgrade of a gift was purchased after the gift was sent
    /// </summary>
    [JsonPropertyName("gift_upgrade_sent")]
    public GiftInfo? GiftUpgradeSent { get; set; }

    /// <summary>
    /// Optional. The domain name of the website on which the user has logged in. More about Telegram Login »
    /// </summary>
    [JsonPropertyName("connected_website")]
    public string? ConnectedWebsite { get; set; }

    /// <summary>
    /// Optional. Service message: the user allowed the bot to write messages after adding it to the attachment
    /// or side menu, launching a Web App from a link, or accepting an explicit request from a Web App sent by
    /// the method requestWriteAccess , or the user was invited to the private chat with the bot by the owner of
    /// the bot
    /// </summary>
    [JsonPropertyName("write_access_allowed")]
    public WriteAccessAllowed? WriteAccessAllowed { get; set; }

    /// <summary>
    /// Optional. Telegram Passport data
    /// </summary>
    [JsonPropertyName("passport_data")]
    public PassportData? PassportData { get; set; }

    /// <summary>
    /// Optional. Service message: a user in the chat triggered another user's proximity alert while sharing Live
    /// Location
    /// </summary>
    [JsonPropertyName("proximity_alert_triggered")]
    public ProximityAlertTriggered? ProximityAlertTriggered { get; set; }

    /// <summary>
    /// Optional. Service message: user boosted the chat
    /// </summary>
    [JsonPropertyName("boost_added")]
    public ChatBoostAdded? BoostAdded { get; set; }

    /// <summary>
    /// Optional. Service message: chat background set
    /// </summary>
    [JsonPropertyName("chat_background_set")]
    public ChatBackground? ChatBackgroundSet { get; set; }

    /// <summary>
    /// Optional. Service message: some tasks in a checklist were marked as done or not done
    /// </summary>
    [JsonPropertyName("checklist_tasks_done")]
    public ChecklistTasksDone? ChecklistTasksDone { get; set; }

    /// <summary>
    /// Optional. Service message: tasks were added to a checklist
    /// </summary>
    [JsonPropertyName("checklist_tasks_added")]
    public ChecklistTasksAdded? ChecklistTasksAdded { get; set; }

    /// <summary>
    /// Optional. Service message: chat or bot added to a Community
    /// </summary>
    [JsonPropertyName("community_chat_added")]
    public CommunityChatAdded? CommunityChatAdded { get; set; }

    /// <summary>
    /// Optional. Service message: chat was joined by a user from a Community
    /// </summary>
    [JsonPropertyName("community_chat_joined")]
    public CommunityChatJoined? CommunityChatJoined { get; set; }

    /// <summary>
    /// Optional. Service message: chat or bot removed from a Community
    /// </summary>
    [JsonPropertyName("community_chat_removed")]
    public CommunityChatRemoved? CommunityChatRemoved { get; set; }

    /// <summary>
    /// Optional. Service message: the price for paid messages in the corresponding direct messages chat of a
    /// channel has changed
    /// </summary>
    [JsonPropertyName("direct_message_price_changed")]
    public DirectMessagePriceChanged? DirectMessagePriceChanged { get; set; }

    /// <summary>
    /// Optional. Service message: forum topic created
    /// </summary>
    [JsonPropertyName("forum_topic_created")]
    public ForumTopicCreated? ForumTopicCreated { get; set; }

    /// <summary>
    /// Optional. Service message: forum topic edited
    /// </summary>
    [JsonPropertyName("forum_topic_edited")]
    public ForumTopicEdited? ForumTopicEdited { get; set; }

    /// <summary>
    /// Optional. Service message: forum topic closed
    /// </summary>
    [JsonPropertyName("forum_topic_closed")]
    public ForumTopicClosed? ForumTopicClosed { get; set; }

    /// <summary>
    /// Optional. Service message: forum topic reopened
    /// </summary>
    [JsonPropertyName("forum_topic_reopened")]
    public ForumTopicReopened? ForumTopicReopened { get; set; }

    /// <summary>
    /// Optional. Service message: the 'General' forum topic hidden
    /// </summary>
    [JsonPropertyName("general_forum_topic_hidden")]
    public GeneralForumTopicHidden? GeneralForumTopicHidden { get; set; }

    /// <summary>
    /// Optional. Service message: the 'General' forum topic unhidden
    /// </summary>
    [JsonPropertyName("general_forum_topic_unhidden")]
    public GeneralForumTopicUnhidden? GeneralForumTopicUnhidden { get; set; }

    /// <summary>
    /// Optional. Service message: a scheduled giveaway was created
    /// </summary>
    [JsonPropertyName("giveaway_created")]
    public GiveawayCreated? GiveawayCreated { get; set; }

    /// <summary>
    /// Optional. The message is a scheduled giveaway message
    /// </summary>
    [JsonPropertyName("giveaway")]
    public Giveaway? Giveaway { get; set; }

    /// <summary>
    /// Optional. A giveaway with public winners was completed
    /// </summary>
    [JsonPropertyName("giveaway_winners")]
    public GiveawayWinners? GiveawayWinners { get; set; }

    /// <summary>
    /// Optional. Service message: a giveaway without public winners was completed
    /// </summary>
    [JsonPropertyName("giveaway_completed")]
    public GiveawayCompleted? GiveawayCompleted { get; set; }

    /// <summary>
    /// Optional. Service message: user created a bot that will be managed by the current bot
    /// </summary>
    [JsonPropertyName("managed_bot_created")]
    public ManagedBotCreated? ManagedBotCreated { get; set; }

    /// <summary>
    /// Optional. Service message: the price for paid messages has changed in the chat
    /// </summary>
    [JsonPropertyName("paid_message_price_changed")]
    public PaidMessagePriceChanged? PaidMessagePriceChanged { get; set; }

    /// <summary>
    /// Optional. Service message: the sender of the message used a link of the other user, which allows sending
    /// messages to the user without paying Telegram Stars
    /// </summary>
    [JsonPropertyName("paid_messages_waived")]
    public PaidMessagesWaived? PaidMessagesWaived { get; set; }

    /// <summary>
    /// Optional. Service message: answer option was added to a poll
    /// </summary>
    [JsonPropertyName("poll_option_added")]
    public PollOptionAdded? PollOptionAdded { get; set; }

    /// <summary>
    /// Optional. Service message: answer option was deleted from a poll
    /// </summary>
    [JsonPropertyName("poll_option_deleted")]
    public PollOptionDeleted? PollOptionDeleted { get; set; }

    /// <summary>
    /// Optional. Service message: a suggested post was approved
    /// </summary>
    [JsonPropertyName("suggested_post_approved")]
    public SuggestedPostApproved? SuggestedPostApproved { get; set; }

    /// <summary>
    /// Optional. Service message: approval of a suggested post has failed
    /// </summary>
    [JsonPropertyName("suggested_post_approval_failed")]
    public SuggestedPostApprovalFailed? SuggestedPostApprovalFailed { get; set; }

    /// <summary>
    /// Optional. Service message: a suggested post was declined
    /// </summary>
    [JsonPropertyName("suggested_post_declined")]
    public SuggestedPostDeclined? SuggestedPostDeclined { get; set; }

    /// <summary>
    /// Optional. Service message: payment for a suggested post was received
    /// </summary>
    [JsonPropertyName("suggested_post_paid")]
    public SuggestedPostPaid? SuggestedPostPaid { get; set; }

    /// <summary>
    /// Optional. Service message: payment for a suggested post was refunded
    /// </summary>
    [JsonPropertyName("suggested_post_refunded")]
    public SuggestedPostRefunded? SuggestedPostRefunded { get; set; }

    /// <summary>
    /// Optional. Service message: a transfer with a TON wallet
    /// </summary>
    [JsonPropertyName("ton_wallet_transfer")]
    public TonWalletTransfer? TonWalletTransfer { get; set; }

    /// <summary>
    /// Optional. Service message: video chat scheduled
    /// </summary>
    [JsonPropertyName("video_chat_scheduled")]
    public VideoChatScheduled? VideoChatScheduled { get; set; }

    /// <summary>
    /// Optional. Service message: video chat started
    /// </summary>
    [JsonPropertyName("video_chat_started")]
    public VideoChatStarted? VideoChatStarted { get; set; }

    /// <summary>
    /// Optional. Service message: video chat ended
    /// </summary>
    [JsonPropertyName("video_chat_ended")]
    public VideoChatEnded? VideoChatEnded { get; set; }

    /// <summary>
    /// Optional. Service message: new participants invited to a video chat
    /// </summary>
    [JsonPropertyName("video_chat_participants_invited")]
    public VideoChatParticipantsInvited? VideoChatParticipantsInvited { get; set; }

    /// <summary>
    /// Optional. Service message: data sent by a Web App
    /// </summary>
    [JsonPropertyName("web_app_data")]
    public WebAppData? WebAppData { get; set; }

    /// <summary>
    /// Optional. Inline keyboard attached to the message. login_url buttons are represented as ordinary url
    /// buttons.
    /// </summary>
    [JsonPropertyName("reply_markup")]
    public InlineKeyboardMarkup? ReplyMarkup { get; set; }
}
