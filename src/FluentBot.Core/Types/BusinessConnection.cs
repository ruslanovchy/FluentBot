using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the connection of the bot with a business account.
/// </summary>
public class BusinessConnection
{
    /// <summary>
    /// Unique identifier of the business connection
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// 	Business account user that created the business connection
    /// </summary>
    [JsonPropertyName("user")]
    [JsonRequired]
    public User User { get; set; } = null!;

    /// <summary>
    /// Identifier of a private chat with the user who created the business connection. 
    /// This number may have more than 32 significant bits and some programming languages may have difficulty/silent defects in interpreting it. 
    /// But it has at most 52 significant bits, so a 64-bit integer or double-precision float type is safe for storing this identifier.
    /// </summary>
    [JsonPropertyName("user_chat_id")]
    public int UserChatId { get; set; }

    /// <summary>
    /// Date the connection was established in Unix time
    /// </summary>
    [JsonPropertyName("date")]
    public int Date { get; set; }

    /// <summary>
    /// Optional. Rights of the business bot
    /// </summary>
    [JsonPropertyName("rights")]
    public BusinessBotRights? Rights { get; set; }

    /// <summary>
    /// True, if the connection is active
    /// </summary>
    [JsonPropertyName("is_enabled")]
    public bool IsEnabled { get; set; }
}
