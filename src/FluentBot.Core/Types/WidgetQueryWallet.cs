using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a TON wallet of the user, which is used in a query from a widget.
/// </summary>
public class WidgetQueryWallet
{
    /// <summary>
    /// Address of the wallet
    /// </summary>
    [JsonPropertyName("address")]
    [JsonRequired]
    public string Address { get; set; } = null!;

    /// <summary>
    /// Balance of the wallet, in the smallest units of the cryptocurrency, as a decimal number
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonRequired]
    public string Amount { get; set; } = null!;

    /// <summary>
    /// Optional. Hex-encoded public key of the wallet; omitted if unknown
    /// </summary>
    [JsonPropertyName("public_key")]
    public string? PublicKey { get; set; }

    /// <summary>
    /// Optional. Base64-encoded serialized StateInit of the wallet contract; omitted if and only if public_key
    /// is omitted
    /// </summary>
    [JsonPropertyName("state_init")]
    public string? StateInit { get; set; }
}
