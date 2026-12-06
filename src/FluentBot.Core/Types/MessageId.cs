using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a unique message identifier.
/// </summary>
public class MessageId
{
    /// <summary>
    /// Unique message identifier. In specific instances (e.g., a message containing a video sent to a big chat),
    /// the server might automatically schedule a message instead of sending it immediately. In such cases, this
    /// field will be 0 and the relevant message will be unusable until it is actually sent.
    /// </summary>
    [JsonPropertyName("message_id")]
    [JsonRequired]
    public long Id { get; set; }
}
