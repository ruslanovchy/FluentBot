using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A cashtag.
/// </summary>
public class RichTextCashtag : RichText
{
    /// <summary>
    /// Type of the rich text, always “cashtag”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The cashtag
    /// </summary>
    [JsonPropertyName("cashtag")]
    [JsonRequired]
    public string Cashtag { get; set; } = null!;
}
