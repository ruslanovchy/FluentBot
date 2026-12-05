using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a unique gift received and owned by a user or a chat.
/// </summary>
public class OwnedGiftUnique : OwnedGift
{
    /// <summary>
    /// Type of the gift, always “unique”
    /// </summary>
    [JsonIgnore]
    public override OwnedGiftType Type => OwnedGiftType.Unique;

    /// <summary>
    /// Information about the unique gift
    /// </summary>
    [JsonPropertyName("gift")]
    [JsonRequired]
    public UniqueGift Gift { get; set; } = null!;

    /// <summary>
    /// Optional. Unique identifier of the received gift for the bot; for gifts received on behalf of business
    /// accounts only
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
    /// Optional. True , if the gift is displayed on the account's profile page; for gifts received on behalf of
    /// business accounts only
    /// </summary>
    [JsonPropertyName("is_saved")]
    public bool? IsSaved { get; set; }

    /// <summary>
    /// Optional. True , if the gift can be transferred to another owner; for gifts received on behalf of
    /// business accounts only
    /// </summary>
    [JsonPropertyName("can_be_transferred")]
    public bool? CanBeTransferred { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that must be paid to transfer the gift; omitted if the bot cannot
    /// transfer the gift
    /// </summary>
    [JsonPropertyName("transfer_star_count")]
    public int? TransferStarCount { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the gift can be transferred. If it is in the past, then the
    /// gift can be transferred now.
    /// </summary>
    [JsonPropertyName("next_transfer_date")]
    public int? NextTransferDate { get; set; }
}
