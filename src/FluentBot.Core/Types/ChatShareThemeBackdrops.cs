using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains a list of backdrops, which can be used as the background of a theme of the screen
/// for sharing a link to a user or a chat.
/// </summary>
public class ChatShareThemeBackdrops
{
    /// <summary>
    /// The list of backdrops
    /// </summary>
    [JsonPropertyName("backdrops")]
    [JsonRequired]
    public IEnumerable<ChatShareThemeBackdrop> Backdrops { get; set; } = [];
}
