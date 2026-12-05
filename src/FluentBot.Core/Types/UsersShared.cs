using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about the users whose identifiers were shared with the bot using a
/// KeyboardButtonRequestUsers button.
/// </summary>
public class UsersShared
{
    /// <summary>
    /// Identifier of the request
    /// </summary>
    [JsonPropertyName("request_id")]
    [JsonRequired]
    public int RequestId { get; set; }

    /// <summary>
    /// Information about users shared with the bot
    /// </summary>
    [JsonPropertyName("users")]
    [JsonRequired]
    public IEnumerable<SharedUser> Users { get; set; } = [];
}
