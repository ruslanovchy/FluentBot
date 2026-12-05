using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a chat member that has some additional privileges.
/// </summary>
public class ChatMemberAdministrator : ChatMember
{
    /// <summary>
    /// The member's status in the chat, always “administrator”
    /// </summary>
    [JsonIgnore]
    public override ChatMemberStatus Status => ChatMemberStatus.Administrator;

    /// <summary>
    /// Information about the user
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// True , if the bot is allowed to edit administrator privileges of that user
    /// </summary>
    [JsonPropertyName("can_be_edited")]
    [JsonRequired]
    public bool CanBeEdited { get; set; }

    /// <summary>
    /// True , if the user's presence in the chat is hidden
    /// </summary>
    [JsonPropertyName("is_anonymous")]
    [JsonRequired]
    public bool IsAnonymous { get; set; }

    /// <summary>
    /// True , if the administrator can access the chat event log, get boost list, see hidden supergroup and
    /// channel members, report spam messages, ignore slow mode, and send messages to the chat without paying
    /// Telegram Stars. Implied by any other administrator privilege.
    /// </summary>
    [JsonPropertyName("can_manage_chat")]
    [JsonRequired]
    public bool CanManageChat { get; set; }

    /// <summary>
    /// True , if the administrator can delete messages of other users
    /// </summary>
    [JsonPropertyName("can_delete_messages")]
    [JsonRequired]
    public bool CanDeleteMessages { get; set; }

    /// <summary>
    /// True , if the administrator can manage video chats
    /// </summary>
    [JsonPropertyName("can_manage_video_chats")]
    [JsonRequired]
    public bool CanManageVideoChats { get; set; }

    /// <summary>
    /// True , if the administrator can restrict, ban or unban chat members, or access supergroup statistics
    /// </summary>
    [JsonPropertyName("can_restrict_members")]
    [JsonRequired]
    public bool CanRestrictMembers { get; set; }

    /// <summary>
    /// True , if the administrator can add new administrators with a subset of their own privileges or demote
    /// administrators that they have promoted, directly or indirectly (promoted by administrators that were
    /// appointed by the user)
    /// </summary>
    [JsonPropertyName("can_promote_members")]
    [JsonRequired]
    public bool CanPromoteMembers { get; set; }

    /// <summary>
    /// True , if the user is allowed to change the chat title, photo and other settings
    /// </summary>
    [JsonPropertyName("can_change_info")]
    [JsonRequired]
    public bool CanChangeInfo { get; set; }

    /// <summary>
    /// True , if the user is allowed to invite new users to the chat
    /// </summary>
    [JsonPropertyName("can_invite_users")]
    [JsonRequired]
    public bool CanInviteUsers { get; set; }

    /// <summary>
    /// True , if the administrator can post stories to the chat
    /// </summary>
    [JsonPropertyName("can_post_stories")]
    [JsonRequired]
    public bool CanPostStories { get; set; }

    /// <summary>
    /// True , if the administrator can edit stories posted by other users, post stories to the chat page, pin
    /// chat stories, and access the chat's story archive
    /// </summary>
    [JsonPropertyName("can_edit_stories")]
    [JsonRequired]
    public bool CanEditStories { get; set; }

    /// <summary>
    /// True , if the administrator can delete stories posted by other users
    /// </summary>
    [JsonPropertyName("can_delete_stories")]
    [JsonRequired]
    public bool CanDeleteStories { get; set; }

    /// <summary>
    /// Optional. True , if the administrator can post messages in the channel, approve suggested posts, or
    /// access channel statistics; for channels only
    /// </summary>
    [JsonPropertyName("can_post_messages")]
    public bool? CanPostMessages { get; set; }

    /// <summary>
    /// Optional. True , if the administrator can edit messages of other users and can pin messages; for channels
    /// only
    /// </summary>
    [JsonPropertyName("can_edit_messages")]
    public bool? CanEditMessages { get; set; }

    /// <summary>
    /// Optional. True , if the user is allowed to pin messages; for groups and supergroups only
    /// </summary>
    [JsonPropertyName("can_pin_messages")]
    public bool? CanPinMessages { get; set; }

    /// <summary>
    /// Optional. True , if the user is allowed to create, rename, close, and reopen forum topics; for
    /// supergroups only
    /// </summary>
    [JsonPropertyName("can_manage_topics")]
    public bool? CanManageTopics { get; set; }

    /// <summary>
    /// Optional. True , if the administrator can manage direct messages of the channel and decline suggested
    /// posts; for channels only
    /// </summary>
    [JsonPropertyName("can_manage_direct_messages")]
    public bool? CanManageDirectMessages { get; set; }

    /// <summary>
    /// Optional. True , if the administrator can edit the tags of regular members; for groups and supergroups
    /// only
    /// </summary>
    [JsonPropertyName("can_manage_tags")]
    public bool? CanManageTags { get; set; }

    /// <summary>
    /// True , if the administrator can manage chat welcome messages or directly send them in the case of bots
    /// </summary>
    [JsonPropertyName("can_send_welcome_messages")]
    [JsonRequired]
    public bool CanSendWelcomeMessages { get; set; }

    /// <summary>
    /// Optional. Custom title for this user
    /// </summary>
    [JsonPropertyName("custom_title")]
    public string? CustomTitle { get; set; }
}
