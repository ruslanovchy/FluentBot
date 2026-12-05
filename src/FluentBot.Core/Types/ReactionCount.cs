using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class ReactionCount
{
    /// <summary>
    /// Type of the reaction
    /// </summary>
    [JsonPropertyName("type")]
    public ReactionType Type { get; set; } = null!;

    /// <summary>
    /// Number of times the reaction was added
    /// </summary>
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }
}
