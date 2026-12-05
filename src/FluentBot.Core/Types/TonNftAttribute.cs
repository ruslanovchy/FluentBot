using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an attribute of an NFT in the TON blockchain.
/// </summary>
public class TonNftAttribute
{
    /// <summary>
    /// Trait type of the attribute
    /// </summary>
    [JsonPropertyName("trait_type")]
    [JsonRequired]
    public string TraitType { get; set; } = null!;

    /// <summary>
    /// Value of the attribute
    /// </summary>
    [JsonPropertyName("value")]
    [JsonRequired]
    public string Value { get; set; } = null!;
}
