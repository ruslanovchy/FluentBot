using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Contains information about a suggested post.
/// </summary>
public class SuggestedPostInfo
{
    /// <summary>
    /// State of the suggested post. Currently, it can be one of “pending”, “approved”, “declined”.
    /// </summary>
    [JsonPropertyName("state")]
    [JsonRequired]
    public string State { get; set; } = null!;

    /// <summary>
    /// Optional. Proposed price of the post. If the field is omitted, then the post is unpaid.
    /// </summary>
    [JsonPropertyName("price")]
    public SuggestedPostPrice? Price { get; set; }

    /// <summary>
    /// Optional. Proposed send date of the post. If the field is omitted, then the post can be published at any
    /// time within 30 days at the sole discretion of the user or administrator who approves it.
    /// </summary>
    [JsonPropertyName("send_date")]
    public int? SendDate { get; set; }
}
