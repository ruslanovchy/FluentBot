using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Contains information about the start page settings of a Telegram Business account.
/// </summary>
public class BusinessIntro
{
    /// <summary>
    /// Optional. Title text of the business intro
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// Optional. Message text of the business intro
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// Optional. Sticker of the business intro
    /// </summary>
    [JsonPropertyName("sticker")]
    public Sticker? Sticker { get; set; }
}
