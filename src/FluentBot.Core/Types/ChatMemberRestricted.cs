using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a chat member that is under certain restrictions in the chat. Supergroups only.
/// </summary>
public class ChatMemberRestricted : ChatMember
{
    /// <summary>
    /// The member's status in the chat, always “restricted”
    /// </summary>
    [JsonIgnore]
    public override ChatMemberStatus Status => ChatMemberStatus.Restricted;

    /// <summary>
    /// Optional. Tag of the member
    /// </summary>
    [JsonPropertyName("tag")]
    public string? Tag { get; set; }

    /// <summary>
    /// Information about the user
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// True , if the user is a member of the chat at the moment of the request
    /// </summary>
    [JsonPropertyName("is_member")]
    [JsonRequired]
    public bool IsMember { get; set; }

    /// <summary>
    /// True , if the user is allowed to send text messages, rich messages, contacts, giveaways, giveaway
    /// winners, invoices, locations and venues
    /// </summary>
    [JsonPropertyName("can_send_messages")]
    [JsonRequired]
    public bool CanSendMessages { get; set; }

    /// <summary>
    /// True , if the user is allowed to send audios
    /// </summary>
    [JsonPropertyName("can_send_audios")]
    [JsonRequired]
    public bool CanSendAudios { get; set; }

    /// <summary>
    /// True , if the user is allowed to send documents
    /// </summary>
    [JsonPropertyName("can_send_documents")]
    [JsonRequired]
    public bool CanSendDocuments { get; set; }

    /// <summary>
    /// True , if the user is allowed to send photos
    /// </summary>
    [JsonPropertyName("can_send_photos")]
    [JsonRequired]
    public bool CanSendPhotos { get; set; }

    /// <summary>
    /// True , if the user is allowed to send videos
    /// </summary>
    [JsonPropertyName("can_send_videos")]
    [JsonRequired]
    public bool CanSendVideos { get; set; }

    /// <summary>
    /// True , if the user is allowed to send video notes
    /// </summary>
    [JsonPropertyName("can_send_video_notes")]
    [JsonRequired]
    public bool CanSendVideoNotes { get; set; }

    /// <summary>
    /// True , if the user is allowed to send voice notes
    /// </summary>
    [JsonPropertyName("can_send_voice_notes")]
    [JsonRequired]
    public bool CanSendVoiceNotes { get; set; }

    /// <summary>
    /// True , if the user is allowed to send polls and checklists
    /// </summary>
    [JsonPropertyName("can_send_polls")]
    [JsonRequired]
    public bool CanSendPolls { get; set; }

    /// <summary>
    /// True , if the user is allowed to send animations, games, stickers, widgets and use inline bots
    /// </summary>
    [JsonPropertyName("can_send_other_messages")]
    [JsonRequired]
    public bool CanSendOtherMessages { get; set; }

    /// <summary>
    /// True , if the user is allowed to add web page previews to their messages
    /// </summary>
    [JsonPropertyName("can_add_web_page_previews")]
    [JsonRequired]
    public bool CanAddWebPagePreviews { get; set; }

    /// <summary>
    /// True , if the user is allowed to react to messages
    /// </summary>
    [JsonPropertyName("can_react_to_messages")]
    [JsonRequired]
    public bool CanReactToMessages { get; set; }

    /// <summary>
    /// True , if the user is allowed to edit their own tag
    /// </summary>
    [JsonPropertyName("can_edit_tag")]
    [JsonRequired]
    public bool CanEditTag { get; set; }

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
    /// True , if the user is allowed to pin messages
    /// </summary>
    [JsonPropertyName("can_pin_messages")]
    [JsonRequired]
    public bool CanPinMessages { get; set; }

    /// <summary>
    /// True , if the user is allowed to create forum topics
    /// </summary>
    [JsonPropertyName("can_manage_topics")]
    [JsonRequired]
    public bool CanManageTopics { get; set; }

    /// <summary>
    /// Date when restrictions will be lifted for this user; Unix time. If 0, then the user is restricted
    /// forever.
    /// </summary>
    [JsonPropertyName("until_date")]
    [JsonRequired]
    public int UntilDate { get; set; }
}
