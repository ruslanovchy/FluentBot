using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The message was originally sent by a known user.
/// </summary>
public class MessageOriginUser : MessageOrigin
{
    [JsonIgnore]
    public override MessageOriginType Type => MessageOriginType.User;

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
