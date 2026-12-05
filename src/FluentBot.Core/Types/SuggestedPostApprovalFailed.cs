using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about the failed approval of a suggested post. Currently, only caused by
/// insufficient user funds at the time of approval.
/// </summary>
public class SuggestedPostApprovalFailed
{
    /// <summary>
    /// Optional. Message containing the suggested post whose approval has failed. Note that the Message object
    /// in this field will not contain the reply_to_message field even if it itself is a reply.
    /// </summary>
    [JsonPropertyName("suggested_post_message")]
    public Message? SuggestedPostMessage { get; set; }

    /// <summary>
    /// Expected price of the post
    /// </summary>
    [JsonPropertyName("price")]
    [JsonRequired]
    public SuggestedPostPrice Price { get; set; } = null!;
}
