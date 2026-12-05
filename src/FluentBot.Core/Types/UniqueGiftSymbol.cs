using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the symbol shown on the pattern of a unique gift.
/// </summary>
public class UniqueGiftSymbol
{
    /// <summary>
    /// Name of the symbol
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
    /// The number of unique gifts that receive this symbol for every 1000 gifts upgraded
    /// </summary>
    [JsonPropertyName("rarity_per_mille")]
    [JsonRequired]
    public int RarityPerMille { get; set; }
}
