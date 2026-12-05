using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a menu button, which opens the bot's list of commands.
/// </summary>
public class MenuButtonCommands : MenuButton
{
    /// <summary>
    /// Type of the button, must be commands
    /// </summary>
    [JsonIgnore]
    public override MenuButtonType Type => MenuButtonType.Commands;
}
