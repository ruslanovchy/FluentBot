using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object defines the criteria used to request a suitable chat. Information about the selected chat
/// will be shared with the bot when the corresponding button is pressed. The bot will be granted the
/// requested rights in the chat if appropriate. More about requesting chats » .
/// </summary>
public class KeyboardButtonRequestChat
{
    /// <summary>
    /// Signed 32-bit identifier of the request, which will be received back in the ChatShared object. Must be
    /// unique within the message.
    /// </summary>
    [JsonPropertyName("request_id")]
    [JsonRequired]
    public long RequestId { get; set; }

    /// <summary>
    /// Pass True to request a channel chat, pass False to request a group or a supergroup chat
    /// </summary>
    [JsonPropertyName("chat_is_channel")]
    [JsonRequired]
    public bool ChatIsChannel { get; set; }

    /// <summary>
    /// Optional. Pass True to request a forum supergroup, pass False to request a non-forum chat. If not
    /// specified, no additional restrictions are applied.
    /// </summary>
    [JsonPropertyName("chat_is_forum")]
    public bool? ChatIsForum { get; set; }

    /// <summary>
    /// Optional. Pass True to request a supergroup or a channel with a username, pass False to request a chat
    /// without a username. If not specified, no additional restrictions are applied.
    /// </summary>
    [JsonPropertyName("chat_has_username")]
    public bool? ChatHasUsername { get; set; }

    /// <summary>
    /// Optional. Pass True to request a chat owned by the user. Otherwise, no additional restrictions are
    /// applied.
    /// </summary>
    [JsonPropertyName("chat_is_created")]
    public bool? ChatIsCreated { get; set; }

    /// <summary>
    /// Optional. A JSON-serialized object listing the required administrator rights of the user in the chat. The
    /// rights must be a superset of bot_administrator_rights . If not specified, no additional restrictions are
    /// applied.
    /// </summary>
    [JsonPropertyName("user_administrator_rights")]
    public ChatAdministratorRights? UserAdministratorRights { get; set; }

    /// <summary>
    /// Optional. A JSON-serialized object listing the required administrator rights of the bot in the chat. The
    /// rights must be a subset of user_administrator_rights . If not specified, no additional restrictions are
    /// applied.
    /// </summary>
    [JsonPropertyName("bot_administrator_rights")]
    public ChatAdministratorRights? BotAdministratorRights { get; set; }

    /// <summary>
    /// Optional. Pass True to request a chat with the bot as a member. Otherwise, no additional restrictions are
    /// applied.
    /// </summary>
    [JsonPropertyName("bot_is_member")]
    public bool? BotIsMember { get; set; }

    /// <summary>
    /// Optional. Pass True to request the chat's title
    /// </summary>
    [JsonPropertyName("request_title")]
    public bool? RequestTitle { get; set; }

    /// <summary>
    /// Optional. Pass True to request the chat's username
    /// </summary>
    [JsonPropertyName("request_username")]
    public bool? RequestUsername { get; set; }

    /// <summary>
    /// Optional. Pass True to request the chat's photo
    /// </summary>
    [JsonPropertyName("request_photo")]
    public bool? RequestPhoto { get; set; }
}
