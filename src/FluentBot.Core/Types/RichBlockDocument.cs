using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a general file, corresponding to the custom HTML tag &lt;tg-document&gt; .
/// </summary>
public class RichBlockDocument : RichBlock
{
    /// <summary>
    /// Type of the block, always “document”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Document;

    /// <summary>
    /// The document
    /// </summary>
    [JsonPropertyName("document")]
    [JsonRequired]
    public Document Document { get; set; } = null!;

    /// <summary>
    /// Optional. Caption of the block
    /// </summary>
    [JsonPropertyName("caption")]
    public RichBlockCaption? Caption { get; set; }
}
