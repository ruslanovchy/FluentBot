using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A table, corresponding to the HTML tag &lt;table&gt; .
/// </summary>
public class RichBlockTable : RichBlock
{
    /// <summary>
    /// Type of the block, always “table”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Table;

    /// <summary>
    /// Cells of the table
    /// </summary>
    [JsonPropertyName("cells")]
    [JsonRequired]
    public IEnumerable<IEnumerable<RichBlockTableCell>> Cells { get; set; } = [];

    /// <summary>
    /// Optional. True , if the table has borders
    /// </summary>
    [JsonPropertyName("is_bordered")]
    public bool? IsBordered { get; set; }

    /// <summary>
    /// Optional. True , if the table is striped
    /// </summary>
    [JsonPropertyName("is_striped")]
    public bool? IsStriped { get; set; }

    /// <summary>
    /// Optional. True , if table cells have smaller indents
    /// </summary>
    [JsonPropertyName("is_compact")]
    public bool? IsCompact { get; set; }

    /// <summary>
    /// Optional. Caption of the table
    /// </summary>
    [JsonPropertyName("caption")]
    public RichText? Caption { get; set; }
}
