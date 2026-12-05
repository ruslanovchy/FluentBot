using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Cell in a table.
/// </summary>
public class RichBlockTableCell
{
    /// <summary>
    /// Optional. Text in the cell. If omitted, then the cell is invisible.
    /// </summary>
    [JsonPropertyName("text")]
    public RichText? Text { get; set; }

    /// <summary>
    /// Optional. True , if the cell is a header cell
    /// </summary>
    [JsonPropertyName("is_header")]
    public bool? IsHeader { get; set; }

    /// <summary>
    /// Optional. The number of columns the cell spans if it is bigger than 1
    /// </summary>
    [JsonPropertyName("colspan")]
    public int? Colspan { get; set; }

    /// <summary>
    /// Optional. The number of rows the cell spans if it is bigger than 1
    /// </summary>
    [JsonPropertyName("rowspan")]
    public int? Rowspan { get; set; }

    /// <summary>
    /// Horizontal cell content alignment. Currently, must be one of “left”, “center”, or “right”.
    /// </summary>
    [JsonPropertyName("align")]
    [JsonRequired]
    public string Align { get; set; } = null!;

    /// <summary>
    /// Vertical cell content alignment. Currently, must be one of “top”, “middle”, or “bottom”.
    /// </summary>
    [JsonPropertyName("valign")]
    [JsonRequired]
    public string Valign { get; set; } = null!;
}
