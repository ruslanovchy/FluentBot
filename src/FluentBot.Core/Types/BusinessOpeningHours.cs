using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the opening hours of a business.
/// </summary>
public class BusinessOpeningHours
{
    /// <summary>
    /// Unique name of the time zone for which the opening hours are defined
    /// </summary>
    [JsonPropertyName("time_zone_name")]
    [JsonRequired]
    public string TimeZoneName { get; set; } = null!;

    /// <summary>
    /// List of time intervals describing business opening hours
    /// </summary>
    [JsonPropertyName("opening_hours")]
    [JsonRequired]
    public IEnumerable<BusinessOpeningHoursInterval> OpeningHours { get; set; } = [];
}
