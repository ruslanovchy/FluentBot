using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents an HTTP link.
/// </summary>
public class Link
{
    /// <summary>
    /// URL of the link
    /// </summary>
    [JsonPropertyName("url")]
    [JsonRequired]
    public string Url { get; set; } = null!;
}
