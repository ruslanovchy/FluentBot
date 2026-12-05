using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes an HTML widget .
/// </summary>
public class Widget
{
    /// <summary>
    /// Optional. Unique identifier of the shared widget, which can be used to send the widget again using the
    /// method sendSharedWidget ; omitted if the widget isn't shared
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Optional. Width of the widget in logical pixels; omitted if the widget must occupy the whole width of the
    /// message bubble
    /// </summary>
    [JsonPropertyName("width")]
    public int? Width { get; set; }

    /// <summary>
    /// Optional. Height of the widget in logical pixels; omitted if the height of the widget isn't fixed
    /// </summary>
    [JsonPropertyName("height")]
    public int? Height { get; set; }

    /// <summary>
    /// HTML code of the widget
    /// </summary>
    [JsonPropertyName("html")]
    [JsonRequired]
    public string Html { get; set; } = null!;

    /// <summary>
    /// Optional. Public data of the widget, which is available wherever the widget is shown. All messages with a
    /// shared widget have the same public data.
    /// </summary>
    [JsonPropertyName("public_data")]
    public string? PublicData { get; set; }

    /// <summary>
    /// Optional. Data of the widget, which is specific to the message
    /// </summary>
    [JsonPropertyName("chat_data")]
    public string? ChatData { get; set; }
}
