using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A hashtag.
/// </summary>
public class RichTextHashtag : RichText
{
    /// <summary>
    /// Type of the rich text, always “hashtag”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Hashtag;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The hashtag
    /// </summary>
    [JsonPropertyName("hashtag")]
    [JsonRequired]
    public string Hashtag { get; set; } = null!;
}
