using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a chat member that has no additional privileges or restrictions.
/// </summary>
public class ChatMemberMember : ChatMember
{
    /// <summary>
    /// The member's status in the chat, always “member”
    /// </summary>
    [JsonIgnore]
    public override ChatMemberStatus Status => ChatMemberStatus.Member;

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
    /// Optional. Date when the user's subscription will expire; Unix time
    /// </summary>
    [JsonPropertyName("until_date")]
    public int? UntilDate { get; set; }
}
