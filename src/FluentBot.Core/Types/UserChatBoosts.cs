using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a list of boosts added to a chat by a user.
/// </summary>
public class UserChatBoosts
{
    /// <summary>
    /// The list of boosts added to the chat by the user
    /// </summary>
    [JsonPropertyName("boosts")]
    [JsonRequired]
    public IEnumerable<ChatBoost> Boosts { get; set; } = [];
}
