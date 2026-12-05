using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the backdrop of a unique gift.
/// </summary>
public class UniqueGiftBackdrop
{
    /// <summary>
    /// Name of the backdrop
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Colors of the backdrop
    /// </summary>
    [JsonPropertyName("colors")]
    [JsonRequired]
    public UniqueGiftBackdropColors Colors { get; set; } = null!;

    /// <summary>
    /// The number of unique gifts that receive this backdrop for every 1000 gifts upgraded
    /// </summary>
    [JsonPropertyName("rarity_per_mille")]
    [JsonRequired]
    public int RarityPerMille { get; set; }
}
