using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The query contains data signed by a TON wallet of the user who sent the query. The data is signed for the
/// domain bot&lt;bot_id&gt; , where &lt;bot_id&gt; is the identifier of the bot.
/// </summary>
public class WidgetQueryTypeSignData : WidgetQueryType
{
    /// <summary>
    /// Type of the query, always “sign_data”
    /// </summary>
    [JsonIgnore]
    public override WidgetQueryTypeKind Type => WidgetQueryTypeKind.SignData;

    /// <summary>
    /// The wallet that signed the data
    /// </summary>
    [JsonPropertyName("wallet")]
    [JsonRequired]
    public WidgetQueryWallet Wallet { get; set; } = null!;

    /// <summary>
    /// JSON-serialized signed data
    /// </summary>
    [JsonPropertyName("sign_data")]
    [JsonRequired]
    public string SignData { get; set; } = null!;
}
