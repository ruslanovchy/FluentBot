using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class TonWalletCard
{
    /// <summary>
    /// Address of the wallet
    /// </summary>
    [JsonPropertyName("address")]
    [JsonRequired]
    public string Address { get; set; } = null!;

    /// <summary>
    /// Balance of the wallet, in the smallest units 
    /// of the cryptocurrency, as a decimal number
    /// </summary>
    [JsonPropertyName("amount")]
    public string Amount { get; set; } = null!;
}
