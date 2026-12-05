using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an incoming inline query. When the user sends an empty query, your bot could
/// return some default or trending results.
/// </summary>
public class InlineQuery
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
    /// Text of the query (up to 256 characters)
    /// </summary>
    [JsonPropertyName("query")]
    [JsonRequired]
    public string Query { get; set; } = null!;

    /// <summary>
    /// Offset of the results to be returned, can be controlled by the bot
    /// </summary>
    [JsonPropertyName("offset")]
    [JsonRequired]
    public string Offset { get; set; } = null!;

    /// <summary>
    /// Optional. Type of the chat from which the inline query was sent. Can be either “sender” for a private
    /// chat with the inline query sender, “private”, “group”, “supergroup”, or “channel”. The chat type should
    /// always be known for requests sent from official clients and most third-party clients, unless the request
    /// was sent from a secret chat.
    /// </summary>
    [JsonPropertyName("chat_type")]
    public string? ChatType { get; set; }

    /// <summary>
    /// Optional. Sender location, only for bots that enabled user location requests via @BotFather or using the
    /// parameter needs_inline_query_location of the method setMySettings
    /// </summary>
    [JsonPropertyName("location")]
    public Location? Location { get; set; }
}
