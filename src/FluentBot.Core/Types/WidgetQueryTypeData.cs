using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The query contains data for the bot.
/// </summary>
public class WidgetQueryTypeData : WidgetQueryType
{
    /// <summary>
    /// Type of the query, always “data”
    /// </summary>
    [JsonIgnore]
    public override WidgetQueryTypeKind Type => WidgetQueryTypeKind.Data;

    /// <summary>
    /// Optional. TON wallet card of the user who sent the query, if it was sent to the bot along with the query
    /// </summary>
    [JsonPropertyName("wallet_card")]
    public TonWalletCard? WalletCard { get; set; }
}
