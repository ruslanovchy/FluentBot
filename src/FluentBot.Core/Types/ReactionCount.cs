using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a reaction added to a message along with the number of times it was added.
/// </summary>
public class ReactionCount
{
    /// <summary>
    /// Type of the reaction
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public ReactionType Type { get; set; } = null!;

    /// <summary>
    /// Number of times the reaction was added
    /// </summary>
    [JsonPropertyName("total_count")]
    [JsonRequired]
    public int TotalCount { get; set; }
}
