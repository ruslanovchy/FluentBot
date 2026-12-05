using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents the bot's short description.
/// </summary>
public class BotShortDescription
{
    /// <summary>
    /// The bot's short description
    /// </summary>
    [JsonPropertyName("short_description")]
    [JsonRequired]
    public string ShortDescription { get; set; } = null!;
}
