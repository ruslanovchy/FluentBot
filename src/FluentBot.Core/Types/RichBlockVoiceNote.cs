using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a voice note, corresponding to the HTML tag &lt;audio&gt; .
/// </summary>
public class RichBlockVoiceNote : RichBlock
{
    /// <summary>
    /// Type of the block, always “voice_note”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.VoiceNote;

    /// <summary>
    /// The voice note
    /// </summary>
    [JsonPropertyName("voice_note")]
    [JsonRequired]
    public Voice VoiceNote { get; set; } = null!;

    /// <summary>
    /// Optional. Caption of the block
    /// </summary>
    [JsonPropertyName("caption")]
    public RichBlockCaption? Caption { get; set; }
}
