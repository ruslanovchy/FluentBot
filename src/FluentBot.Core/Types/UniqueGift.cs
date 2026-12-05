using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a unique gift that was upgraded from a regular gift.
/// </summary>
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
    /// Unique name of the gift. This name can be used in https://t.me/nft/... links and story areas.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Unique number of the upgraded gift among gifts upgraded from the same regular gift
    /// </summary>
    [JsonPropertyName("number")]
    [JsonRequired]
    public int Number { get; set; }

    /// <summary>
    /// Model of the gift
    /// </summary>
    [JsonPropertyName("model")]
    [JsonRequired]
    public UniqueGiftModel Model { get; set; } = null!;

    /// <summary>
    /// Symbol of the gift
    /// </summary>
    [JsonPropertyName("symbol")]
    [JsonRequired]
    public UniqueGiftSymbol Symbol { get; set; } = null!;

    /// <summary>
    /// Backdrop of the gift
    /// </summary>
    [JsonPropertyName("backdrop")]
    [JsonRequired]
    public UniqueGiftBackdrop Backdrop { get; set; } = null!;

    /// <summary>
    /// Optional. True , if the original regular gift was exclusively purchasable by Telegram Premium subscribers
    /// </summary>
    [JsonPropertyName("is_premium")]
    public bool? IsPremium { get; set; }

    /// <summary>
    /// Optional. True , if the gift was used to craft another gift and isn't available anymore
    /// </summary>
    [JsonPropertyName("is_burned")]
    public bool? IsBurned { get; set; }

    /// <summary>
    /// Optional. True , if the gift is assigned from the TON blockchain and can't be resold or transferred in
    /// Telegram
    /// </summary>
    [JsonPropertyName("is_from_blockchain")]
    public bool? IsFromBlockchain { get; set; }

    /// <summary>
    /// Optional. The color scheme that can be used by the gift's owner for the chat's name, replies to messages
    /// and link previews; for business account gifts and gifts that are currently on sale only
    /// </summary>
    [JsonPropertyName("colors")]
    public UniqueGiftColors? Colors { get; set; }

    /// <summary>
    /// Optional. Information about the chat that published the gift
    /// </summary>
    [JsonPropertyName("publisher_chat")]
    public Chat? PublisherChat { get; set; }
}
