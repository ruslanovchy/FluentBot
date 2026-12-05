using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering all administrators of a specific group or supergroup chat.
/// </summary>
public class BotCommandScopeChatAdministrators : BotCommandScope
{
    /// <summary>
    /// Scope type, must be chat_administrators
    /// </summary>
    [JsonIgnore]
    public override BotCommandScopeType Type => BotCommandScopeType.ChatAdministrators;

    /// <summary>
    /// Unique identifier for the target chat or username of the target supergroup in the format @username .
    /// Channel direct messages chats and channel chats aren't supported.
    /// </summary>
    [JsonPropertyName("chat_id")]
    [JsonRequired]
    public object ChatId { get; set; } = null!;
}
