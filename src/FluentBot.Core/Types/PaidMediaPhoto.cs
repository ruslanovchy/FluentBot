using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The paid media is a photo.
/// </summary>
public class PaidMediaPhoto : PaidMedia
{
    [JsonIgnore]
    public override PaidMediaType Type => PaidMediaType.Photo;

    /// <summary>
    /// The photo
    /// </summary>
    [JsonPropertyName("photo")]
    [JsonRequired]
    public IEnumerable<PhotoSize> Photo { get; set; } = [];
}
