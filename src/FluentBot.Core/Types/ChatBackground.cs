using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a chat background.
/// </summary>
public class ChatBackground
{
    /// <summary>
    /// Type of the background
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public BackgroundType Type { get; set; } = null!;
}
