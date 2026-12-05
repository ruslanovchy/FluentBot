using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a result of an inline query that was chosen by the user and sent to their chat partner.
/// </summary>
public class ChosenInlineResult
{
    /// <summary>
    /// The unique identifier for the result that was chosen
    /// </summary>
    [JsonPropertyName("result_id")]
    [JsonRequired]
    public string ResultId { get; set; } = null!;

    /// <summary>
    /// The user that chose the result
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Optional. Sender location, only for bots that enabled user location requests via @BotFather or using the
    /// parameter needs_inline_query_location of the method setMySettings
    /// </summary>
    [JsonPropertyName("location")]
    public Location? Location { get; set; }

    /// <summary>
    /// Optional. Identifier of the sent inline message. Available only if there is an inline keyboard attached
    /// to the message. Will also be received in callback queries and can be used to edit the message.
    /// </summary>
    [JsonPropertyName("inline_message_id")]
    public string? InlineMessageId { get; set; }

    /// <summary>
    /// The query that was used to obtain the result
    /// </summary>
    [JsonPropertyName("query")]
    [JsonRequired]
    public string Query { get; set; } = null!;
}
