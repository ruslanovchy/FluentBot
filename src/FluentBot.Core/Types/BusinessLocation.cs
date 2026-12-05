using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Contains information about the location of a Telegram Business account.
/// </summary>
public class BusinessLocation
{
    /// <summary>
    /// Address of the business
    /// </summary>
    [JsonPropertyName("address")]
    [JsonRequired]
    public string Address { get; set; } = null!;

    /// <summary>
    /// Optional. Location of the business
    /// </summary>
    [JsonPropertyName("location")]
    public Location? Location { get; set; }
}
