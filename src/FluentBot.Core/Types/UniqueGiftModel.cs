using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the model of a unique gift.
/// </summary>
public class UniqueGiftModel
{
    /// <summary>
    /// Name of the model
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    /// <summary>
    /// The sticker that represents the unique gift
    /// </summary>
    [JsonPropertyName("sticker")]
    [JsonRequired]
    public Sticker Sticker { get; set; } = null!;

    /// <summary>
    /// The number of unique gifts that receive this model for every 1000 gift upgrades. Always 0 for crafted
    /// gifts.
    /// </summary>
    [JsonPropertyName("rarity_per_mille")]
    [JsonRequired]
    public int RarityPerMille { get; set; }

    /// <summary>
    /// Optional. Rarity of the model if it is a crafted model. Currently, can be “uncommon”, “rare”, “epic”, or
    /// “legendary”.
    /// </summary>
    [JsonPropertyName("rarity")]
    public string? Rarity { get; set; }
}
