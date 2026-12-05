using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents the content of a service message, sent whenever a user in the chat triggers a
/// proximity alert set by another user.
/// </summary>
public class ProximityAlertTriggered
{
    /// <summary>
    /// User that triggered the alert
    /// </summary>
    [JsonPropertyName("traveler")]
    [JsonRequired]
    public User Traveler { get; set; } = null!;

    /// <summary>
    /// User that set the alert
    /// </summary>
    [JsonPropertyName("watcher")]
    [JsonRequired]
    public User Watcher { get; set; } = null!;

    /// <summary>
    /// The distance between the users
    /// </summary>
    [JsonPropertyName("distance")]
    [JsonRequired]
    public int Distance { get; set; }
}
