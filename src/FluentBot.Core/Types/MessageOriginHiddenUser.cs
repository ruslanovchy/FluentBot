using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The message was originally sent by an unknown user.
/// </summary>
public class MessageOriginHiddenUser : MessageOrigin
{
    [JsonIgnore]
    public override MessageOriginType Type => MessageOriginType.HiddenUser;

    /// <summary>
    /// Date the message was sent originally in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Name of the user that sent the message originally
    /// </summary>
    [JsonPropertyName("sender_user_name")]
    [JsonRequired]
    public string SenderUserName { get; set; } = null!;
}
