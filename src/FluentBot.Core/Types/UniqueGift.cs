using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class UniqueGift
{
    /// <summary>
    /// Identifier of the regular gift from which the gift was upgraded
    /// </summary>
    [JsonPropertyName("gift_id")]
    [JsonRequired]
    public string GiftId { get; set; } = null!;

    /// <summary>
    /// Human-readable name of the regular gift from which this unique gift was upgraded
    /// </summary>
    [JsonPropertyName("base_name")]
    [JsonRequired]
    public string BaseName { get; set; } = null!;

    /// <summary>
    /// Unique number of the upgraded gift among gifts upgraded from the same regular gift
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; }
}
