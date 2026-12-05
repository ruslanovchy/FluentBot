using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a chat member that isn't currently a member of the chat, but may join it themselves.
/// </summary>
public class ChatMemberLeft : ChatMember
{
    /// <summary>
    /// The member's status in the chat, always “left”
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
}
