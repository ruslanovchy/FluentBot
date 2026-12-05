using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a chat member that was banned in the chat and can't return to the chat or view chat messages.
/// </summary>
public class ChatMemberBanned : ChatMember
{
    /// <summary>
    /// The member's status in the chat, always “kicked”
    /// </summary>
    [JsonPropertyName("status")]
    [JsonRequired]
    public string Status { get; set; } = null!;

    /// <summary>
    /// Information about the user
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// Date when restrictions will be lifted for this user; Unix time. If 0, then the user is banned forever.
    /// </summary>
    [JsonPropertyName("until_date")]
    [JsonRequired]
    public int UntilDate { get; set; }
}
