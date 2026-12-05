using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class WidgetQueryType
{
    /// <summary>
    /// Type of the query, always “data”
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = null!;

    public TonWalletCard MyProperty { get; set; }
}
