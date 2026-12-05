using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about the chat owner leaving the chat.
/// </summary>
public class ChatOwnerLeft
{
    /// <summary>
    /// Optional. The user who will become the new owner of the chat if the previous owner does not return to the
    /// chat
    /// </summary>
    [JsonPropertyName("new_owner")]
    public User? NewOwner { get; set; }
}
