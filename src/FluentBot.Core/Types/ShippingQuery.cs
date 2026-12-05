using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about an incoming shipping query.
/// </summary>
public class ShippingQuery
{
    /// <summary>
    /// Unique query identifier
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; set; } = null!;

    /// <summary>
    /// User who sent the query
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Bot-specified invoice payload
    /// </summary>
    [JsonPropertyName("invoice_payload")]
    [JsonRequired]
    public string InvoicePayload { get; set; } = null!;

    /// <summary>
    /// User-specified shipping address
    /// </summary>
    [JsonPropertyName("shipping_address")]
    [JsonRequired]
    public ShippingAddress ShippingAddress { get; set; } = null!;
}
