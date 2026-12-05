using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a TON wallet card, which is shown on the profile page of a user to everyone.
/// </summary>
public class TonWalletCard
{
    /// <summary>
    /// Address of the wallet
    /// </summary>
    [JsonPropertyName("address")]
    [JsonRequired]
    public string Address { get; set; } = null!;

    /// <summary>
    /// Balance of the wallet, in the smallest units of the cryptocurrency, as a decimal number
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonRequired]
    public string Amount { get; set; } = null!;

    /// <summary>
    /// Stickers placed on the card
    /// </summary>
    [JsonPropertyName("stickers")]
    [JsonRequired]
    public IEnumerable<TonWalletCardSticker> Stickers { get; set; } = [];

    /// <summary>
    /// Optional. Address of the NFT of one of the stickers, whose colors must be used for the card background;
    /// omitted if the default background must be used
    /// </summary>
    [JsonPropertyName("background_nft_address")]
    public string? BackgroundNftAddress { get; set; }
}
