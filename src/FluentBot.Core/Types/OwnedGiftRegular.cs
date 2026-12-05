using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a regular gift owned by a user or a chat.
/// </summary>
public class OwnedGiftRegular : OwnedGift
{
    /// <summary>
    /// Type of the gift, always “regular”
    /// </summary>
    [JsonIgnore]
    public override OwnedGiftType Type => OwnedGiftType.Regular;

    /// <summary>
    /// Information about the regular gift
    /// </summary>
    [JsonPropertyName("gift")]
    [JsonRequired]
    public Gift Gift { get; set; } = null!;

    /// <summary>
    /// Optional. Unique identifier of the gift for the bot; for gifts received on behalf of business accounts
    /// only
    /// </summary>
    [JsonPropertyName("owned_gift_id")]
    public string? OwnedGiftId { get; set; }

    /// <summary>
    /// Optional. Sender of the gift if it is a known user
    /// </summary>
    [JsonPropertyName("sender_user")]
    public User? SenderUser { get; set; }

    /// <summary>
    /// Date the gift was sent in Unix time
    /// </summary>
    [JsonPropertyName("send_date")]
    [JsonRequired]
    public int SendDate { get; set; }

    /// <summary>
    /// Optional. Text of the message that was added to the gift
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the text
    /// </summary>
    [JsonPropertyName("entities")]
    public IEnumerable<MessageEntity>? Entities { get; set; }

    /// <summary>
    /// Optional. True , if the sender and gift text are shown only to the gift receiver; otherwise, everyone
    /// will be able to see them
    /// </summary>
    [JsonPropertyName("is_private")]
    public bool? IsPrivate { get; set; }

    /// <summary>
    /// Optional. True , if the gift is displayed on the account's profile page; for gifts received on behalf of
    /// business accounts only
    /// </summary>
    [JsonPropertyName("is_saved")]
    public bool? IsSaved { get; set; }

    /// <summary>
    /// Optional. True , if the gift can be upgraded to a unique gift; for gifts received on behalf of business
    /// accounts only
    /// </summary>
    [JsonPropertyName("can_be_upgraded")]
    public bool? CanBeUpgraded { get; set; }

    /// <summary>
    /// Optional. True , if the gift was refunded and isn't available anymore
    /// </summary>
    [JsonPropertyName("was_refunded")]
    public bool? WasRefunded { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that can be claimed by the receiver instead of the gift; omitted if
    /// the gift cannot be converted to Telegram Stars; for gifts received on behalf of business accounts only
    /// </summary>
    [JsonPropertyName("convert_star_count")]
    public int? ConvertStarCount { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that were paid for the ability to upgrade the gift
    /// </summary>
    [JsonPropertyName("prepaid_upgrade_star_count")]
    public int? PrepaidUpgradeStarCount { get; set; }

    /// <summary>
    /// Optional. True , if the gift's upgrade was purchased after the gift was sent; for gifts received on
    /// behalf of business accounts only
    /// </summary>
    [JsonPropertyName("is_upgrade_separate")]
    public bool? IsUpgradeSeparate { get; set; }

    /// <summary>
    /// Optional. Unique number reserved for this gift when upgraded. See the number field in UniqueGift .
    /// </summary>
    [JsonPropertyName("unique_gift_number")]
    public int? UniqueGiftNumber { get; set; }
}
