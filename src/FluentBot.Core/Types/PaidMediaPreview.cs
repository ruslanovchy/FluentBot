using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media isn't available before the payment.
/// </summary>
public class PaidMediaPreview : PaidMedia
{
    /// <summary>
    /// Type of the paid media, always “preview”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Optional. Media width as defined by the sender
    /// </summary>
    [JsonPropertyName("width")]
    public int? Width { get; set; }

    /// <summary>
    /// Optional. Media height as defined by the sender
    /// </summary>
    [JsonPropertyName("height")]
    public int? Height { get; set; }

    /// <summary>
    /// Optional. Duration of the media in seconds as defined by the sender
    /// </summary>
    [JsonPropertyName("duration")]
    public int? Duration { get; set; }
}
