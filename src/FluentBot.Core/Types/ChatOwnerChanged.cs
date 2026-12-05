using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about an ownership change in the chat.
/// </summary>
public class ChatOwnerChanged
{
    /// <summary>
    /// The new owner of the chat
    /// </summary>
    [JsonPropertyName("new_owner")]
    [JsonRequired]
    public User NewOwner { get; set; } = null!;
}
