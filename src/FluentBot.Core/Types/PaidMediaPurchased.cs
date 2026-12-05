using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about a paid media purchase.
/// </summary>
public class PaidMediaPurchased
{
    /// <summary>
    /// User who purchased the media
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Bot-specified paid media payload
    /// </summary>
    [JsonPropertyName("paid_media_payload")]
    [JsonRequired]
    public string PaidMediaPayload { get; set; } = null!;
}
