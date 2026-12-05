using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the types of gifts that can be gifted to a user or a chat.
/// </summary>
public class AcceptedGiftTypes
{
    /// <summary>
    /// True , if unlimited regular gifts are accepted
    /// </summary>
    [JsonPropertyName("unlimited_gifts")]
    [JsonRequired]
    public bool UnlimitedGifts { get; set; }

    /// <summary>
    /// True , if limited regular gifts are accepted
    /// </summary>
    [JsonPropertyName("limited_gifts")]
    [JsonRequired]
    public bool LimitedGifts { get; set; }

    /// <summary>
    /// True , if unique gifts or gifts that can be upgraded to unique for free are accepted
    /// </summary>
    [JsonPropertyName("unique_gifts")]
    [JsonRequired]
    public bool UniqueGifts { get; set; }

    /// <summary>
    /// True , if a Telegram Premium subscription is accepted
    /// </summary>
    [JsonPropertyName("premium_subscription")]
    [JsonRequired]
    public bool PremiumSubscription { get; set; }

    /// <summary>
    /// True , if transfers of unique gifts from channels are accepted
    /// </summary>
    [JsonPropertyName("gifts_from_channels")]
    [JsonRequired]
    public bool GiftsFromChannels { get; set; }
}
