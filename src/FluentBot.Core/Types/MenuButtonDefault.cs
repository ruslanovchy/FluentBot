using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes that no specific value for the menu button was set.
/// </summary>
public class MenuButtonDefault
{
    /// <summary>
    /// Type of the button, must be default
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;
}
