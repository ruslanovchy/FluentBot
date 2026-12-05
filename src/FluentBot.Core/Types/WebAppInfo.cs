using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a Web App .
/// </summary>
public class WebAppInfo
{
    /// <summary>
    /// An HTTPS URL of a Web App to be opened with additional data as specified in Initializing Web Apps
    /// </summary>
    [JsonPropertyName("url")]
    [JsonRequired]
    public string Url { get; set; } = null!;
}
