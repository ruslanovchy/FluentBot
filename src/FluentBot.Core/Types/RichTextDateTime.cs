using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Formatted date and time.
/// </summary>
public class RichTextDateTime : RichText
{
    /// <summary>
    /// Type of the rich text, always “date_time”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.DateTime;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The Unix time associated with the entity
    /// </summary>
    [JsonPropertyName("unix_time")]
    [JsonRequired]
    public int UnixTime { get; set; }

    /// <summary>
    /// The string that defines the formatting of the date and time. See date-time entity formatting for more
    /// details.
    /// </summary>
    [JsonPropertyName("date_time_format")]
    [JsonRequired]
    public string DateTimeFormat { get; set; } = null!;
}
