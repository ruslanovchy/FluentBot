using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The theme based on a unique gift owned by the user or the chat.
/// </summary>
public class ChatShareThemeUniqueGift : ChatShareTheme
{
    /// <summary>
    /// Type of the theme, always “unique_gift”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The gift
    /// </summary>
    [JsonPropertyName("gift")]
    [JsonRequired]
    public UniqueGift Gift { get; set; } = null!;
}
