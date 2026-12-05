using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a map, corresponding to the custom HTML tag &lt;tg-map&gt; .
/// </summary>
public class RichBlockMap : RichBlock
{
    /// <summary>
    /// Type of the block, always “map”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Map;

    /// <summary>
    /// Location of the center of the map
    /// </summary>
    [JsonPropertyName("location")]
    [JsonRequired]
    public Location Location { get; set; } = null!;

    /// <summary>
    /// Map zoom level
    /// </summary>
    [JsonPropertyName("zoom")]
    [JsonRequired]
    public int Zoom { get; set; }

    /// <summary>
    /// Expected width of the map
    /// </summary>
    [JsonPropertyName("width")]
    [JsonRequired]
    public int Width { get; set; }

    /// <summary>
    /// Expected height of the map
    /// </summary>
    [JsonPropertyName("height")]
    [JsonRequired]
    public int Height { get; set; }

    /// <summary>
    /// Optional. Caption of the block
    /// </summary>
    [JsonPropertyName("caption")]
    public RichBlockCaption? Caption { get; set; }
}
