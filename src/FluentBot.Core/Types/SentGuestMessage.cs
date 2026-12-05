using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes an inline message sent by a guest bot.
/// </summary>
public class SentGuestMessage
{
    /// <summary>
    /// Identifier of the sent inline message
    /// </summary>
    [JsonPropertyName("inline_message_id")]
    [JsonRequired]
    public string InlineMessageId { get; set; } = null!;
}
