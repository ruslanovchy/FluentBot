using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an incoming callback query from a callback button in an inline keyboard or in a
/// rich message . If the button that originated the query belongs to a message sent by the bot, the field
/// message will be present, unless the field inline_message_id is used instead as specified by the parameter
/// callback_query_mode of the method setMySettings . If the button belongs to a message sent via the bot (in
/// inline mode ), the field inline_message_id will be present. Exactly one of the fields data or
/// game_short_name will be present.
/// </summary>
public class CallbackQuery
{
    /// <summary>
    /// Unique identifier for this query
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; set; } = null!;

    /// <summary>
    /// Sender
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Optional. Message sent by the bot with the callback button that originated the query
    /// </summary>
    [JsonPropertyName("message")]
    [JsonConverter(typeof(MaybeInaccessibleMessageConverter))]
    public MaybeInaccessibleMessage? Message { get; set; }

    /// <summary>
    /// Optional. Identifier of the message sent via the bot in inline mode, that originated the query. Can also
    /// be present for messages sent by the bot, depending on the parameter callback_query_mode of the method
    /// setMySettings .
    /// </summary>
    [JsonPropertyName("inline_message_id")]
    public string? InlineMessageId { get; set; }

    /// <summary>
    /// Global identifier, uniquely corresponding to the chat to which the message with the callback button was
    /// sent. Useful for high scores in games .
    /// </summary>
    [JsonPropertyName("chat_instance")]
    [JsonRequired]
    public string ChatInstance { get; set; } = null!;

    /// <summary>
    /// Optional. Data associated with the callback button. Be aware that the message that originated the query
    /// can contain no callback buttons with this data.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; set; }

    /// <summary>
    /// Optional. Short name of a Game to be returned, serves as the unique identifier for the game
    /// </summary>
    [JsonPropertyName("game_short_name")]
    public string? GameShortName { get; set; }
}
