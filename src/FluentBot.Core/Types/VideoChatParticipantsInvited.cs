using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about new members invited to a video chat.
/// </summary>
public class VideoChatParticipantsInvited
{
    /// <summary>
    /// New members that were invited to the video chat
    /// </summary>
    [JsonPropertyName("users")]
    [JsonRequired]
    public IEnumerable<User> Users { get; set; } = [];
}
