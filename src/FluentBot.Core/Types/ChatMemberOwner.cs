using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a chat member that owns the chat and has all administrator privileges.
/// </summary>
public class ChatMemberOwner : ChatMember
{
    /// <summary>
    /// The member's status in the chat, always “creator”
    /// </summary>
    [JsonIgnore]
    public override ChatMemberStatus Status => ChatMemberStatus.Creator;

    /// <summary>
    /// Information about the user
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// True , if the user's presence in the chat is hidden
    /// </summary>
    [JsonPropertyName("is_anonymous")]
    [JsonRequired]
    public bool IsAnonymous { get; set; }

    /// <summary>
    /// Optional. Custom title for this user
    /// </summary>
    [JsonPropertyName("custom_title")]
    public string? CustomTitle { get; set; }
}
