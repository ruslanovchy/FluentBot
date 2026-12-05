using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The query notifies the bot about a transaction sent from a TON wallet of the user who sent the query.
/// </summary>
public class WidgetQueryTypeSentTransaction : WidgetQueryType
{
    /// <summary>
    /// Type of the query, always “sent_transaction”
    /// </summary>
    [JsonIgnore]
    public override WidgetQueryTypeKind Type => WidgetQueryTypeKind.SentTransaction;

    /// <summary>
    /// The wallet from which the transaction was sent
    /// </summary>
    [JsonPropertyName("wallet")]
    [JsonRequired]
    public WidgetQueryWallet Wallet { get; set; } = null!;

    /// <summary>
    /// Value of msg_hash of the transaction
    /// </summary>
    [JsonPropertyName("msg_hash")]
    [JsonRequired]
    public string MsgHash { get; set; } = null!;
}
