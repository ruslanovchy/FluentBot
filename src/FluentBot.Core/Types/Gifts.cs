using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a list of gifts.
/// </summary>
public class Gifts
{
    /// <summary>
    /// The list of gifts
    /// </summary>
    [JsonPropertyName("gifts")]
    [JsonRequired]
    public IEnumerable<Gift> GiftsArray { get; set; } = [];
}
