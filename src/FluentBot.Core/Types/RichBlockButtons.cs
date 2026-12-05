using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block containing a list of buttons that are shown in one row, corresponding to the custom HTML tag
/// &lt;tg-button-row&gt; .
/// </summary>
public class RichBlockButtons : RichBlock
{
    /// <summary>
    /// Type of the block, always “buttons”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Buttons;

    /// <summary>
    /// The buttons
    /// </summary>
    [JsonPropertyName("buttons")]
    [JsonRequired]
    public IEnumerable<RichMessageButton> Buttons { get; set; } = [];

    /// <summary>
    /// Optional. Horizontal alignment of the buttons. Currently, must be one of “left”, “center”, or “right”.
    /// </summary>
    [JsonPropertyName("align")]
    public string? Align { get; set; }
}
