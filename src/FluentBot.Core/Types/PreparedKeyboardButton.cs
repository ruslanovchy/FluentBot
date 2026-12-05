using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a keyboard button to be used by a user of a Mini App.
/// </summary>
public class PreparedKeyboardButton
{
    /// <summary>
    /// Unique identifier of the keyboard button
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; set; } = null!;
}
