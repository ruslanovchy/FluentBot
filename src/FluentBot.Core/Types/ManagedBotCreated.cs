using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about the bot that was created to be managed by the current bot.
/// </summary>
public class ManagedBotCreated
{
    /// <summary>
    /// Information about the bot. The bot's token can be fetched using the method getManagedBotToken .
    /// </summary>
    [JsonPropertyName("bot")]
    [JsonRequired]
    public User Bot { get; set; } = null!;
}
