using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a bot command.
/// </summary>
public class BotCommand
{
    /// <summary>
    /// Text of the command; 1-32 characters. Can contain only lowercase English letters, digits and underscores.
    /// </summary>
    [JsonPropertyName("command")]
    [JsonRequired]
    public string Command { get; set; } = null!;

    /// <summary>
    /// Description of the command; 1-256 characters
    /// </summary>
    [JsonPropertyName("description")]
    [JsonRequired]
    public string Description { get; set; } = null!;

    /// <summary>
    /// Optional. True , if the command sends an ephemeral message, which can be seen only by the sender of the
    /// message and the bot
    /// </summary>
    [JsonPropertyName("is_ephemeral")]
    public bool? IsEphemeral { get; set; }
}
