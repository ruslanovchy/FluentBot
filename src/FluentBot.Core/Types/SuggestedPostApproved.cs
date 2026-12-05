using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about the approval of a suggested post.
/// </summary>
public class SuggestedPostApproved
{
    /// <summary>
    /// Optional. Message containing the suggested post. Note that the Message object in this field will not
    /// contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("suggested_post_message")]
    public Message? SuggestedPostMessage { get; set; }

    /// <summary>
    /// Optional. Amount paid for the post
    /// </summary>
    [JsonPropertyName("price")]
    public SuggestedPostPrice? Price { get; set; }

    /// <summary>
    /// Date when the post will be published
    /// </summary>
    [JsonPropertyName("send_date")]
    [JsonRequired]
    public int SendDate { get; set; }
}
