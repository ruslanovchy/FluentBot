using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a “Thinking…” placeholder, corresponding to the custom HTML tag &lt;tg-thinking&gt; . The
/// block may be used only in sendRichMessageDraft ; therefore, it can't be received in messages. See
/// https://t.me/addemoji/AIActions for examples of custom emoji that are recommended for usage in the block.
/// </summary>
public class RichBlockThinking : RichBlock
{
    /// <summary>
    /// Type of the block, always “thinking”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.Thinking;

    /// <summary>
    /// Text of the block. See https://t.me/addemoji/AIActions for examples of custom emoji that are recommended
    /// for usage in the block.
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;
}
