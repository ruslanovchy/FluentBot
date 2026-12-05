using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about a video chat scheduled in the chat.
/// </summary>
public class VideoChatScheduled
{
    /// <summary>
    /// Point in time (Unix timestamp) when the video chat is supposed to be started by a chat administrator
    /// </summary>
    [JsonPropertyName("start_date")]
    [JsonRequired]
    public int StartDate { get; set; }
}
