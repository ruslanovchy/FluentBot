using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a block in a rich formatted message. Currently, it can be any of the following
/// types:
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RichBlockParagraph), "paragraph")]
[JsonDerivedType(typeof(RichBlockSectionHeading), "heading")]
[JsonDerivedType(typeof(RichBlockPreformatted), "pre")]
[JsonDerivedType(typeof(RichBlockFooter), "footer")]
[JsonDerivedType(typeof(RichBlockDivider), "divider")]
[JsonDerivedType(typeof(RichBlockMathematicalExpression), "mathematical_expression")]
[JsonDerivedType(typeof(RichBlockAnchor), "anchor")]
[JsonDerivedType(typeof(RichBlockList), "list")]
[JsonDerivedType(typeof(RichBlockBlockQuotation), "blockquote")]
[JsonDerivedType(typeof(RichBlockExpandableBlockQuotation), "expandable_blockquote")]
[JsonDerivedType(typeof(RichBlockPullQuotation), "pullquote")]
[JsonDerivedType(typeof(RichBlockCollage), "collage")]
[JsonDerivedType(typeof(RichBlockSlideshow), "slideshow")]
[JsonDerivedType(typeof(RichBlockTable), "table")]
[JsonDerivedType(typeof(RichBlockDetails), "details")]
[JsonDerivedType(typeof(RichBlockMap), "map")]
[JsonDerivedType(typeof(RichBlockButtons), "buttons")]
[JsonDerivedType(typeof(RichBlockAnimation), "animation")]
[JsonDerivedType(typeof(RichBlockAudio), "audio")]
[JsonDerivedType(typeof(RichBlockDocument), "document")]
[JsonDerivedType(typeof(RichBlockPhoto), "photo")]
[JsonDerivedType(typeof(RichBlockVideo), "video")]
[JsonDerivedType(typeof(RichBlockVoiceNote), "voice_note")]
[JsonDerivedType(typeof(RichBlockThinking), "thinking")]
public abstract class RichBlock
{
    /// <summary>
    /// Type of the block.
    /// </summary>
    [JsonPropertyName("type")]
    public abstract RichBlockType Type { get; }
}
