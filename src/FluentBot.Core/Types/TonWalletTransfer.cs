using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes a service message about a transfer with a TON wallet.
/// </summary>
public class TonWalletTransfer
{
    /// <summary>
    /// Unique identifier of the transaction; may be empty if the transfer hasn't been sent yet
    /// </summary>
    [JsonPropertyName("transaction_id")]
    [JsonRequired]
    public string TransactionId { get; set; } = null!;

    /// <summary>
    /// Address of the transfer peer in the TON blockchain
    /// </summary>
    [JsonPropertyName("peer_address")]
    [JsonRequired]
    public string PeerAddress { get; set; } = null!;

    /// <summary>
    /// The amount of transferred cryptocurrency, in the smallest units of the cryptocurrency, as a decimal
    /// number; negative for outgoing transfers
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonRequired]
    public string Amount { get; set; } = null!;

    /// <summary>
    /// Optional. Comment added to the transfer; omitted if the comment is encrypted
    /// </summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; set; }
}
