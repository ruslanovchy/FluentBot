using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A reference.
/// </summary>
public class RichTextReference : RichText
{
    /// <summary>
    /// Type of the rich text, always “reference”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.Reference;

    /// <summary>
    /// Text of the reference
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The name of the reference
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
