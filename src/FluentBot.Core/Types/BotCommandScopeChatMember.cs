using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering a specific member of a group or supergroup chat.
/// </summary>
public class BotCommandScopeChatMember : BotCommandScope
{
    /// <summary>
    /// Scope type, must be chat_member
    /// </summary>
    [JsonIgnore]
    public override BotCommandScopeType Type => BotCommandScopeType.ChatMember;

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
    public long UserId { get; set; }
}
