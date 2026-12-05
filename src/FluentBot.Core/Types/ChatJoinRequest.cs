using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a join request sent to a chat.
/// </summary>
public class ChatJoinRequest
{
    /// <summary>
    /// Chat to which the request was sent
    /// </summary>
    [JsonPropertyName("chat")]
    [JsonRequired]
    public Chat Chat { get; set; } = null!;

    /// <summary>
    /// User that sent the join request
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Identifier of a private chat with the user who sent the join request. This number may have more than 32
    /// significant bits and some programming languages may have difficulty/silent defects in interpreting it.
    /// But it has at most 52 significant bits, so a 64-bit integer or double-precision float type is safe for
    /// storing this identifier. The bot can use this identifier for 5 minutes to send messages until the join
    /// request is processed, assuming no other administrator contacted the user.
    /// </summary>
    [JsonPropertyName("user_chat_id")]
    [JsonRequired]
    public long UserChatId { get; set; }

    /// <summary>
    /// Date the request was sent in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    [JsonRequired]
    public int Date { get; set; }

    /// <summary>
    /// Optional. Bio of the user
    /// </summary>
    [JsonPropertyName("bio")]
    public string? Bio { get; set; }

    /// <summary>
    /// Optional. Chat invite link that was used by the user to send the join request
    /// </summary>
    [JsonPropertyName("invite_link")]
    public ChatInviteLink? InviteLink { get; set; }

    /// <summary>
    /// Optional. Identifier of the join request query; for bots assigned to process join requests only. If
    /// present, then the bot must call sendChatJoinRequestWebApp or directly call answerChatJoinRequestQuery
    /// within 10 seconds.
    /// </summary>
    [JsonPropertyName("query_id")]
    public string? QueryId { get; set; }
}
