using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents the scope of bot commands, covering all group and supergroup chats.
/// </summary>
public class BotCommandScopeAllGroupChats
{
    /// <summary>
    /// Scope type, must be all_group_chats
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;
}
