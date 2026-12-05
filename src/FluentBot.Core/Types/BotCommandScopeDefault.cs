using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the default scope of bot commands. Default commands are used if no commands with a narrower
/// scope are specified for the user.
/// </summary>
public class BotCommandScopeDefault
{
    /// <summary>
    /// Scope type, must be default
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;
}
