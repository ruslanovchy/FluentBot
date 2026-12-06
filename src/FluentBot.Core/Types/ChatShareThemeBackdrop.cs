using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a backdrop, which can be used as the background of a theme of the screen for
/// sharing a link to a user or a chat.
/// </summary>
public class ChatShareThemeBackdrop
{
    /// <summary>
    /// Unique identifier of the backdrop
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public long Id { get; set; }

    /// <summary>
    /// Name of the backdrop
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Colors of the backdrop
    /// </summary>
    [JsonPropertyName("colors")]
    [JsonRequired]
    public UniqueGiftBackdropColors Colors { get; set; } = null!;
}
