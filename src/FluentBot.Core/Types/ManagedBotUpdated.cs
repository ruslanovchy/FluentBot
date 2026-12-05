using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about the creation, token update, or owner update of a bot that is
/// managed by the current bot.
/// </summary>
public class ManagedBotUpdated
{
    /// <summary>
    /// User that created the bot
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// Information about the bot. The token of the bot can be fetched using the method getManagedBotToken .
    /// </summary>
    [JsonPropertyName("bot")]
    [JsonRequired]
    public User Bot { get; set; } = null!;
}
