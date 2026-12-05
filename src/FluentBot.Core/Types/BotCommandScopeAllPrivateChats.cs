using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering all private chats.
/// </summary>
public class BotCommandScopeAllPrivateChats
{
    /// <summary>
    /// Scope type, must be all_private_chats
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;
}
