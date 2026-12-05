using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The background is a freeform gradient that rotates after every message in the chat.
/// </summary>
public class BackgroundFillFreeformGradient : BackgroundFill
{
    /// <summary>
    /// Type of the background fill, always “freeform_gradient”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// A list of the 3 or 4 base colors that are used to generate the freeform gradient in the RGB24 format
    /// </summary>
    [JsonPropertyName("colors")]
    [JsonRequired]
    public IEnumerable<int> Colors { get; set; } = [];
}
