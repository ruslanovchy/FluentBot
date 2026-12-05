using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The message was originally sent by a known user.
/// </summary>
public class MessageOriginUser : MessageOrigin
{
    /// <summary>
    /// Type of the message origin, always “user”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Date the message was sent originally in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// User that sent the message originally
    /// </summary>
    [JsonPropertyName("sender_user")]
    [JsonRequired]
    public User SenderUser { get; set; } = null!;
}
