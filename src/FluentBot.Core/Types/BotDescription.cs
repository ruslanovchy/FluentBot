using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents the bot's description.
/// </summary>
public class BotDescription
{
    /// <summary>
    /// The bot's description
    /// </summary>
    [JsonPropertyName("description")]
    [JsonRequired]
    public string Description { get; set; } = null!;
}
