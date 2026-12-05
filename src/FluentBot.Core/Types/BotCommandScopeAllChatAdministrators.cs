using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering all group and supergroup chat administrators.
/// </summary>
public class BotCommandScopeAllChatAdministrators : BotCommandScope
{
    /// <summary>
    /// Scope type, must be all_chat_administrators
    /// </summary>
    [JsonIgnore]
    public override BotCommandScopeType Type => BotCommandScopeType.AllChatAdministrators;
}
