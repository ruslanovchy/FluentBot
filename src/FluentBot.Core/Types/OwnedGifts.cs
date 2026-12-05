using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Contains the list of gifts received and owned by a user or a chat.
/// </summary>
public class OwnedGifts
{
    /// <summary>
    /// The total number of gifts owned by the user or the chat
    /// </summary>
    [JsonPropertyName("total_count")]
    [JsonRequired]
    public int TotalCount { get; set; }

    /// <summary>
    /// The list of gifts
    /// </summary>
    [JsonPropertyName("gifts")]
    [JsonRequired]
    public IEnumerable<OwnedGift> Gifts { get; set; } = [];

    /// <summary>
    /// Optional. Offset for the next request. If empty, then there are no more results.
    /// </summary>
    [JsonPropertyName("next_offset")]
    public string? NextOffset { get; set; }
}
