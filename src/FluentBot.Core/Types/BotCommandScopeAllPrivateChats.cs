using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering all private chats.
/// </summary>
public class BotCommandScopeAllPrivateChats : BotCommandScope
{
    /// <summary>
    /// Scope type, must be all_private_chats
    /// </summary>
    [JsonIgnore]
    public override BotCommandScopeType Type => BotCommandScopeType.AllPrivateChats;
}
