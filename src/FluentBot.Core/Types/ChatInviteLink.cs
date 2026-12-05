using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents an invite link for a chat.
/// </summary>
public class ChatInviteLink
{
    /// <summary>
    /// The invite link. If the link was created by another chat administrator, then the second part of the link
    /// will be replaced with “…”.
    /// </summary>
    [JsonPropertyName("invite_link")]
    [JsonRequired]
    public string InviteLink { get; set; } = null!;

    /// <summary>
    /// Creator of the link
    /// </summary>
    [JsonPropertyName("creator")]
    [JsonRequired]
    public User Creator { get; set; } = null!;

    /// <summary>
    /// True , if users joining the chat via the link need to be approved by chat administrators
    /// </summary>
    [JsonPropertyName("creates_join_request")]
    [JsonRequired]
    public bool CreatesJoinRequest { get; set; }

    /// <summary>
    /// True , if the link is primary
    /// </summary>
    [JsonPropertyName("is_primary")]
    [JsonRequired]
    public bool IsPrimary { get; set; }

    /// <summary>
    /// True , if the link is revoked
    /// </summary>
    [JsonPropertyName("is_revoked")]
    [JsonRequired]
    public bool IsRevoked { get; set; }

    /// <summary>
    /// Optional. Invite link name
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the link will expire or has expired
    /// </summary>
    [JsonPropertyName("expire_date")]
    public int? ExpireDate { get; set; }

    /// <summary>
    /// Optional. The maximum number of users that can be members of the chat simultaneously after joining the
    /// chat via this invite link; 1-99999
    /// </summary>
    [JsonPropertyName("member_limit")]
    public int? MemberLimit { get; set; }

    /// <summary>
    /// Optional. Number of pending join requests created using this link
    /// </summary>
    [JsonPropertyName("pending_join_request_count")]
    public int? PendingJoinRequestCount { get; set; }

    /// <summary>
    /// Optional. The number of seconds the subscription will be active for before the next payment
    /// </summary>
    [JsonPropertyName("subscription_period")]
    public int? SubscriptionPeriod { get; set; }

    /// <summary>
    /// Optional. The amount of Telegram Stars a user must pay initially and after each subsequent subscription
    /// period to be a member of the chat using the link
    /// </summary>
    [JsonPropertyName("subscription_price")]
    public int? SubscriptionPrice { get; set; }
}
