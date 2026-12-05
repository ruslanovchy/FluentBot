using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering a specific member of a group or supergroup chat.
/// </summary>
public class BotCommandScopeChatMember
{
    /// <summary>
    /// Scope type, must be chat_member
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Unique identifier for the target chat or username of the target supergroup in the format @username .
    /// Channel direct messages chats and channel chats aren't supported.
    /// </summary>
    [JsonPropertyName("chat_id")]
    [JsonRequired]
    public object ChatId { get; set; } = null!;

    /// <summary>
    /// Unique identifier of the target user
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonRequired]
    public int UserId { get; set; }
}
