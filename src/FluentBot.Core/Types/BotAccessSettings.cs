using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the access settings of a bot.
/// </summary>
public class BotAccessSettings
{
    /// <summary>
    /// True , if only selected users can access the bot. The bot's owner can always access it.
    /// </summary>
    [JsonPropertyName("is_access_restricted")]
    [JsonRequired]
    public bool IsAccessRestricted { get; set; }

    /// <summary>
    /// Optional. The list of other users who have access to the bot if the access is restricted
    /// </summary>
    [JsonPropertyName("added_users")]
    public IEnumerable<User>? AddedUsers { get; set; }
}
