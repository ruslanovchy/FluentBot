using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains full information about a chat.
/// </summary>
public class ChatFullInfo
{
    /// <summary>
    /// Unique identifier for this chat. This number may have more than 32 significant bits and some programming
    /// languages may have difficulty/silent defects in interpreting it. But it has at most 52 significant bits,
    /// so a signed 64-bit integer or double-precision float type is safe for storing this identifier.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public long Id { get; set; }

    /// <summary>
    /// Type of the chat, can be either “private”, “group”, “supergroup” or “channel”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Optional. Title, for supergroups, channels and group chats
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// Optional. Username, for private chats, supergroups and channels if available
    /// </summary>
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    /// <summary>
    /// Optional. First name of the other party in a private chat
    /// </summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    /// <summary>
    /// Optional. Last name of the other party in a private chat
    /// </summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary>
    /// Optional. True , if the supergroup chat is a forum (has topics enabled)
    /// </summary>
    [JsonPropertyName("is_forum")]
    public bool? IsForum { get; set; }

    /// <summary>
    /// Optional. True , if the chat is the direct messages chat of a channel
    /// </summary>
    [JsonPropertyName("is_direct_messages")]
    public bool? IsDirectMessages { get; set; }

    /// <summary>
    /// Identifier of the accent color for the chat name and backgrounds of the chat photo, reply header, and
    /// link preview. See accent colors for more details.
    /// </summary>
    [JsonPropertyName("accent_color_id")]
    [JsonRequired]
    public int AccentColorId { get; set; }

    /// <summary>
    /// The maximum number of reactions that can be set on a message in the chat
    /// </summary>
    [JsonPropertyName("max_reaction_count")]
    [JsonRequired]
    public int MaxReactionCount { get; set; }

    /// <summary>
    /// Optional. Chat photo
    /// </summary>
    [JsonPropertyName("photo")]
    public ChatPhoto? Photo { get; set; }

    /// <summary>
    /// Optional. If non-empty, the list of all active chat usernames ; for private chats, supergroups and
    /// channels
    /// </summary>
    [JsonPropertyName("active_usernames")]
    public IEnumerable<string>? ActiveUsernames { get; set; }

    /// <summary>
    /// Optional. For private chats, the date of birth of the user
    /// </summary>
    [JsonPropertyName("birthdate")]
    public Birthdate? Birthdate { get; set; }

    /// <summary>
    /// Optional. For private chats with business accounts, the intro of the business
    /// </summary>
    [JsonPropertyName("business_intro")]
    public BusinessIntro? BusinessIntro { get; set; }

    /// <summary>
    /// Optional. For private chats with business accounts, the location of the business
    /// </summary>
    [JsonPropertyName("business_location")]
    public BusinessLocation? BusinessLocation { get; set; }

    /// <summary>
    /// Optional. For private chats with business accounts, the opening hours of the business
    /// </summary>
    [JsonPropertyName("business_opening_hours")]
    public BusinessOpeningHours? BusinessOpeningHours { get; set; }

    /// <summary>
    /// Optional. For private chats, the personal channel of the user
    /// </summary>
    [JsonPropertyName("personal_chat")]
    public Chat? PersonalChat { get; set; }

    /// <summary>
    /// Optional. Information about the corresponding channel chat; for direct messages chats only
    /// </summary>
    [JsonPropertyName("parent_chat")]
    public Chat? ParentChat { get; set; }

    /// <summary>
    /// Optional. List of available reactions allowed in the chat. If omitted, then all emoji reactions are
    /// allowed.
    /// </summary>
    [JsonPropertyName("available_reactions")]
    public IEnumerable<ReactionType>? AvailableReactions { get; set; }

    /// <summary>
    /// Optional. Custom emoji identifier of the emoji chosen by the chat for the reply header and link preview
    /// background
    /// </summary>
    [JsonPropertyName("background_custom_emoji_id")]
    public string? BackgroundCustomEmojiId { get; set; }

    /// <summary>
    /// Optional. Identifier of the accent color for the chat's profile background. See profile accent colors for
    /// more details.
    /// </summary>
    [JsonPropertyName("profile_accent_color_id")]
    public int? ProfileAccentColorId { get; set; }

    /// <summary>
    /// Optional. Custom emoji identifier of the emoji chosen by the chat for its profile background
    /// </summary>
    [JsonPropertyName("profile_background_custom_emoji_id")]
    public string? ProfileBackgroundCustomEmojiId { get; set; }

    /// <summary>
    /// Optional. Custom emoji identifier of the emoji status of the chat or the other party in a private chat
    /// </summary>
    [JsonPropertyName("emoji_status_custom_emoji_id")]
    public string? EmojiStatusCustomEmojiId { get; set; }

    /// <summary>
    /// Optional. Expiration date of the emoji status of the chat or the other party in a private chat, in Unix
    /// time, if any
    /// </summary>
    [JsonPropertyName("emoji_status_expiration_date")]
    public int? EmojiStatusExpirationDate { get; set; }

    /// <summary>
    /// Optional. Bio of the other party in a private chat
    /// </summary>
    [JsonPropertyName("bio")]
    public string? Bio { get; set; }

    /// <summary>
    /// Optional. True , if the privacy settings of the other party in the private chat allow using
    /// tg://user?id=&lt;user_id&gt; links only in chats with the user
    /// </summary>
    [JsonPropertyName("has_private_forwards")]
    public bool? HasPrivateForwards { get; set; }

    /// <summary>
    /// Optional. True , if the privacy settings of the other party restrict sending voice and video note
    /// messages in the private chat
    /// </summary>
    [JsonPropertyName("has_restricted_voice_and_video_messages")]
    public bool? HasRestrictedVoiceAndVideoMessages { get; set; }

    /// <summary>
    /// Optional. True , if users need to join the supergroup before they can send messages
    /// </summary>
    [JsonPropertyName("join_to_send_messages")]
    public bool? JoinToSendMessages { get; set; }

    /// <summary>
    /// Optional. True , if all users directly joining the supergroup without using an invite link need to be
    /// approved by supergroup administrators
    /// </summary>
    [JsonPropertyName("join_by_request")]
    public bool? JoinByRequest { get; set; }

    /// <summary>
    /// Optional. Description, for groups, supergroups and channel chats
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Optional. Primary invite link, for groups, supergroups and channel chats
    /// </summary>
    [JsonPropertyName("invite_link")]
    public string? InviteLink { get; set; }

    /// <summary>
    /// Optional. The most recent pinned message (by sending date)
    /// </summary>
    [JsonPropertyName("pinned_message")]
    public Message? PinnedMessage { get; set; }

    /// <summary>
    /// Optional. Default chat member permissions, for groups and supergroups
    /// </summary>
    [JsonPropertyName("permissions")]
    public ChatPermissions? Permissions { get; set; }

    /// <summary>
    /// Information about types of gifts that are accepted by the chat or by the corresponding user for private
    /// chats
    /// </summary>
    [JsonPropertyName("accepted_gift_types")]
    [JsonRequired]
    public AcceptedGiftTypes AcceptedGiftTypes { get; set; } = null!;

    /// <summary>
    /// Optional. True , if paid media messages can be sent or forwarded to the channel chat. The field is
    /// available only for channel chats.
    /// </summary>
    [JsonPropertyName("can_send_paid_media")]
    public bool? CanSendPaidMedia { get; set; }

    /// <summary>
    /// Optional. For supergroups, the minimum allowed delay between consecutive messages sent by each
    /// unprivileged user; in seconds
    /// </summary>
    [JsonPropertyName("slow_mode_delay")]
    public int? SlowModeDelay { get; set; }

    /// <summary>
    /// Optional. For supergroups, the minimum number of boosts that a non-administrator user needs to add in
    /// order to ignore slow mode and chat permissions
    /// </summary>
    [JsonPropertyName("unrestrict_boost_count")]
    public int? UnrestrictBoostCount { get; set; }

    /// <summary>
    /// Optional. The time after which all messages sent to the chat will be automatically deleted; in seconds
    /// </summary>
    [JsonPropertyName("message_auto_delete_time")]
    public int? MessageAutoDeleteTime { get; set; }

    /// <summary>
    /// Optional. True , if aggressive anti-spam checks are enabled in the supergroup. The field is only
    /// available to chat administrators.
    /// </summary>
    [JsonPropertyName("has_aggressive_anti_spam_enabled")]
    public bool? HasAggressiveAntiSpamEnabled { get; set; }

    /// <summary>
    /// Optional. True , if non-administrators can only get the list of bots and administrators in the chat
    /// </summary>
    [JsonPropertyName("has_hidden_members")]
    public bool? HasHiddenMembers { get; set; }

    /// <summary>
    /// Optional. True , if messages from the chat can't be forwarded to other chats
    /// </summary>
    [JsonPropertyName("has_protected_content")]
    public bool? HasProtectedContent { get; set; }

    /// <summary>
    /// Optional. True , if new chat members will have access to old messages; available only to chat
    /// administrators
    /// </summary>
    [JsonPropertyName("has_visible_history")]
    public bool? HasVisibleHistory { get; set; }

    /// <summary>
    /// Optional. For supergroups, name of the group sticker set
    /// </summary>
    [JsonPropertyName("sticker_set_name")]
    public string? StickerSetName { get; set; }

    /// <summary>
    /// Optional. True , if the bot can change the group sticker set
    /// </summary>
    [JsonPropertyName("can_set_sticker_set")]
    public bool? CanSetStickerSet { get; set; }

    /// <summary>
    /// Optional. For supergroups, the name of the group's custom emoji sticker set. Custom emoji from this set
    /// can be used by all users and bots in the group.
    /// </summary>
    [JsonPropertyName("custom_emoji_sticker_set_name")]
    public string? CustomEmojiStickerSetName { get; set; }

    /// <summary>
    /// Optional. Unique identifier for the linked chat, i.e. the discussion group identifier for a channel and
    /// vice versa; for supergroups and channel chats. This identifier may be greater than 32 bits and some
    /// programming languages may have difficulty/silent defects in interpreting it. But it is smaller than 52
    /// bits, so a signed 64-bit integer or double-precision float type is safe for storing this identifier.
    /// </summary>
    [JsonPropertyName("linked_chat_id")]
    public int? LinkedChatId { get; set; }

    /// <summary>
    /// Optional. For supergroups, the location to which the supergroup is connected
    /// </summary>
    [JsonPropertyName("location")]
    public ChatLocation? Location { get; set; }

    /// <summary>
    /// Optional. For private chats, the rating of the user if any
    /// </summary>
    [JsonPropertyName("rating")]
    public UserRating? Rating { get; set; }

    /// <summary>
    /// Optional. For private chats, the first audio added to the profile of the user
    /// </summary>
    [JsonPropertyName("first_profile_audio")]
    public Audio? FirstProfileAudio { get; set; }

    /// <summary>
    /// Optional. The color scheme based on a unique gift that must be used for the chat's name, message replies
    /// and link previews
    /// </summary>
    [JsonPropertyName("unique_gift_colors")]
    public UniqueGiftColors? UniqueGiftColors { get; set; }

    /// <summary>
    /// Optional. The number of Telegram Stars a general user has to pay to send a message to the chat
    /// </summary>
    [JsonPropertyName("paid_message_star_count")]
    public int? PaidMessageStarCount { get; set; }

    /// <summary>
    /// Optional. The bot that processes join request queries in the chat. The field is only available to chat
    /// administrators.
    /// </summary>
    [JsonPropertyName("guard_bot")]
    public User? GuardBot { get; set; }

    /// <summary>
    /// Optional. The Community to which the chat belongs
    /// </summary>
    [JsonPropertyName("community")]
    public Community? Community { get; set; }

    /// <summary>
    /// Optional. For private chats, the TON wallet card of the user, which is shown on their profile page
    /// </summary>
    [JsonPropertyName("ton_wallet_card")]
    public TonWalletCard? TonWalletCard { get; set; }

    /// <summary>
    /// Optional. For private chats, supergroups and channels, the theme of the screen for sharing a link to the
    /// user or the chat; omitted if the default theme is used
    /// </summary>
    [JsonPropertyName("share_theme")]
    public ChatShareTheme? ShareTheme { get; set; }
}
