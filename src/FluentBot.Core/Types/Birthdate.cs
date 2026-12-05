using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the birthdate of a user.
/// </summary>
public class Birthdate
{
    /// <summary>
    /// Day of the user's birth; 1-31
    /// </summary>
    [JsonPropertyName("day")]
    [JsonRequired]
    public int Day { get; set; }

    /// <summary>
    /// Month of the user's birth; 1-12
    /// </summary>
    [JsonPropertyName("month")]
    [JsonRequired]
    public int Month { get; set; }

    /// <summary>
    /// Optional. Year of the user's birth
    /// </summary>
    [JsonPropertyName("year")]
    public int? Year { get; set; }
}
