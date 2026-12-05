using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents changes in the status of a chat member.
/// </summary>
public class ChatMemberUpdated
{
    /// <summary>
    /// Chat the user belongs to
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// Performer of the action, which resulted in the change
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Date the change was done in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Previous information about the chat member
    /// </summary>
    [JsonPropertyName("old_chat_member")]
    [JsonRequired]
    public ChatMember OldChatMember { get; set; } = null!;

    /// <summary>
    /// New information about the chat member
    /// </summary>
    [JsonPropertyName("new_chat_member")]
    [JsonRequired]
    public ChatMember NewChatMember { get; set; } = null!;

    /// <summary>
    /// Optional. Chat invite link, which was used by the user to join the chat; for joining by invite link
    /// events only
    /// </summary>
    [JsonPropertyName("invite_link")]
    public ChatInviteLink? InviteLink { get; set; }

    /// <summary>
    /// Optional. True , if the user joined the chat after sending a direct join request without using an invite
    /// link and being approved by an administrator
    /// </summary>
    [JsonPropertyName("via_join_request")]
    public bool? ViaJoinRequest { get; set; }

    /// <summary>
    /// Optional. True , if the user joined the chat via a chat folder invite link
    /// </summary>
    [JsonPropertyName("via_chat_folder_invite_link")]
    public bool? ViaChatFolderInviteLink { get; set; }
}
