using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about the rejection of a suggested post.
/// </summary>
public class SuggestedPostDeclined
{
    /// <summary>
    /// Optional. Message containing the suggested post. Note that the Message object in this field will not
    /// contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("suggested_post_message")]
    public Message? SuggestedPostMessage { get; set; }

    /// <summary>
    /// Optional. Comment with which the post was declined
    /// </summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; set; }
}
