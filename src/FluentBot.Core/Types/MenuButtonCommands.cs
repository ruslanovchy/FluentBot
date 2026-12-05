using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a menu button, which opens the bot's list of commands.
/// </summary>
public class MenuButtonCommands
{
    /// <summary>
    /// Type of the button, must be commands
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;
}
