using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the default scope of bot commands. Default commands are used if no commands with a narrower
/// scope are specified for the user.
/// </summary>
public class BotCommandScopeDefault : BotCommandScope
{
    /// <summary>
    /// Scope type, must be default
    /// </summary>
    [JsonIgnore]
    public override BotCommandScopeType Type => BotCommandScopeType.Default;
}
