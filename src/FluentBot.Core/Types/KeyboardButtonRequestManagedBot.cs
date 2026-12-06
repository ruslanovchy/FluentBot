using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object defines the parameters for the creation of a managed bot. Information about the created bot
/// will be shared with the bot using the update managed_bot and a Message with the field managed_bot_created
/// .
/// </summary>
public class KeyboardButtonRequestManagedBot
{
    /// <summary>
    /// Signed 32-bit identifier of the request. Must be unique within the message.
    /// </summary>
    [JsonPropertyName("request_id")]
    [JsonRequired]
    public long RequestId { get; set; }

    /// <summary>
    /// Optional. Suggested name for the bot
    /// </summary>
    [JsonPropertyName("suggested_name")]
    public string? SuggestedName { get; set; }

    /// <summary>
    /// Optional. Suggested username for the bot. The username must end with “bot”. If the user creating the bot
    /// has a Telegram Premium subscription, then the username can also end with “agent”, “ai”, “app”, “game”, or
    /// “gay”; in this case, the username will be assigned to the bot as a secondary username, and a regular
    /// username ending with “bot” will be assigned to the bot automatically.
    /// </summary>
    [JsonPropertyName("suggested_username")]
    public string? SuggestedUsername { get; set; }
}
