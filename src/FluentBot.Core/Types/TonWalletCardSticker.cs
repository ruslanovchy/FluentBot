using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a sticker on a TON wallet card.
/// </summary>
public class TonWalletCardSticker
{
    /// <summary>
    /// Position of the sticker on the card
    /// </summary>
    [JsonPropertyName("position")]
    [JsonRequired]
    public AreaPosition Position { get; set; } = null!;

    /// <summary>
    /// The NFT shown as the sticker
    /// </summary>
    [JsonPropertyName("nft")]
    [JsonRequired]
    public TonNft Nft { get; set; } = null!;
}
