using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the physical address of a location.
/// </summary>
public class LocationAddress
{
    /// <summary>
    /// The two-letter ISO 3166-1 alpha-2 country code of the country where the location is located
    /// </summary>
    [JsonPropertyName("country_code")]
    [JsonRequired]
    public string CountryCode { get; set; } = null!;

    /// <summary>
    /// Optional. State of the location
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; set; }

    /// <summary>
    /// Optional. City of the location
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; set; }

    /// <summary>
    /// Optional. Street address of the location
    /// </summary>
    [JsonPropertyName("street")]
    public string? Street { get; set; }
}
