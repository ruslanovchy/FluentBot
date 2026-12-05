using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// An address in the TON blockchain.
/// </summary>
public class RichTextTonAddress : RichText
{
    /// <summary>
    /// Type of the rich text, always “ton_address”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Text of the address
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The address
    /// </summary>
    [JsonPropertyName("address")]
    [JsonRequired]
    public string Address { get; set; } = null!;
}
