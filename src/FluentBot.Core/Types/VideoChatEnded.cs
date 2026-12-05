using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about a video chat ended in the chat.
/// </summary>
public class VideoChatEnded
{
    /// <summary>
    /// Video chat duration in seconds
    /// </summary>
    [JsonPropertyName("duration")]
    [JsonRequired]
    public int Duration { get; set; }
}
