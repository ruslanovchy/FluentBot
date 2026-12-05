using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an NFT in the TON blockchain.
/// </summary>
public class TonNft
{
    /// <summary>
    /// Address of the NFT
    /// </summary>
    [JsonPropertyName("address")]
    [JsonRequired]
    public string Address { get; set; } = null!;

    /// <summary>
    /// Optional. Address of the collection to which the NFT belongs; omitted if unknown
    /// </summary>
    [JsonPropertyName("collection_address")]
    public string? CollectionAddress { get; set; }

    /// <summary>
    /// Index of the NFT among all NFTs from the collection as a decimal number
    /// </summary>
    [JsonPropertyName("index")]
    [JsonRequired]
    public string Index { get; set; } = null!;

    /// <summary>
    /// Name of the NFT
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Description of the NFT
    /// </summary>
    [JsonPropertyName("description")]
    [JsonRequired]
    public string Description { get; set; } = null!;

    /// <summary>
    /// Optional. Attributes of the NFT
    /// </summary>
    [JsonPropertyName("attributes")]
    public IEnumerable<TonNftAttribute>? Attributes { get; set; }

    /// <summary>
    /// Optional. The unique gift corresponding to the NFT
    /// </summary>
    [JsonPropertyName("gift")]
    public UniqueGift? Gift { get; set; }
}
