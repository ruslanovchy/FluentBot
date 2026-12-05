using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about a chat being joined by a user from a community.
/// </summary>
public class CommunityChatJoined
{
    /// <summary>
    /// The community from which the chat was joined
    /// </summary>
    [JsonPropertyName("community")]
    [JsonRequired]
    public Community Community { get; set; } = null!;
}
