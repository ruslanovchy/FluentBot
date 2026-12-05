using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes paid media. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(PaidMediaLivePhoto), "live_photo")]
[JsonDerivedType(typeof(PaidMediaPhoto), "photo")]
[JsonDerivedType(typeof(PaidMediaPreview), "preview")]
[JsonDerivedType(typeof(PaidMediaVideo), "video")]
public abstract class PaidMedia
{
    /// <summary>Type of the paid media</summary>
    [JsonPropertyName("type")]
    public abstract PaidMediaType Type { get; }
}
