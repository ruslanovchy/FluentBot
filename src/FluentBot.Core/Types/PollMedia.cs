using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// At most one of the optional fields can be present in any given object.
/// </summary>
public class PollMedia
{
    /// <summary>
    /// Optional. Media is an animation, information about the animation
    /// </summary>
    [JsonPropertyName("animation")]
    public Animation? Animation { get; set; }

    /// <summary>
    /// Optional. Media is an audio file, information about the file; currently, can't be received in a poll
    /// option
    /// </summary>
    [JsonPropertyName("audio")]
    public Audio? Audio { get; set; }

    /// <summary>
    /// Optional. Media is a general file, information about the file; currently, can't be received in a poll
    /// option
    /// </summary>
    [JsonPropertyName("document")]
    public Document? Document { get; set; }

    /// <summary>
    /// Optional. The HTTP link attached to the poll option
    /// </summary>
    [JsonPropertyName("link")]
    public Link? Link { get; set; }

    /// <summary>
    /// Optional. Media is a live photo, information about the live photo
    /// </summary>
    [JsonPropertyName("live_photo")]
    public LivePhoto? LivePhoto { get; set; }

    /// <summary>
    /// Optional. Media is a shared location, information about the location
    /// </summary>
    [JsonPropertyName("location")]
    public Location? Location { get; set; }

    /// <summary>
    /// Optional. Media is a photo, available sizes of the photo
    /// </summary>
    [JsonPropertyName("photo")]
    public IEnumerable<PhotoSize>? Photo { get; set; }

    /// <summary>
    /// Optional. Media is a sticker, information about the sticker; currently, for poll options only
    /// </summary>
    [JsonPropertyName("sticker")]
    public Sticker? Sticker { get; set; }

    /// <summary>
    /// Optional. Media is a venue, information about the venue
    /// </summary>
    [JsonPropertyName("venue")]
    public Venue? Venue { get; set; }

    /// <summary>
    /// Optional. Media is a video, information about the video
    /// </summary>
    [JsonPropertyName("video")]
    public Video? Video { get; set; }
}
