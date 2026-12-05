using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about a chat or a bot being added to a community.
/// </summary>
public class CommunityChatAdded
{
    /// <summary>
    /// The new community to which the chat or the bot belongs
    /// </summary>
    [JsonPropertyName("community")]
    [JsonRequired]
    public Community Community { get; set; } = null!;
}
