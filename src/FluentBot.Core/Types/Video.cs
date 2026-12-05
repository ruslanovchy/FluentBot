using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a video file.
/// </summary>
public class Video
{
    /// <summary>
    /// Identifier for this file, which can be used to download or reuse the file
    /// </summary>
    [JsonPropertyName("file_id")]
    [JsonRequired]
    public string FileId { get; set; } = null!;

    /// <summary>
    /// Unique identifier for this file, which is supposed to be the same over time and for different bots. Can't
    /// be used to download or reuse the file.
    /// </summary>
    [JsonPropertyName("file_unique_id")]
    [JsonRequired]
    public string FileUniqueId { get; set; } = null!;

    /// <summary>
    /// Video width as defined by the sender
    /// </summary>
    [JsonPropertyName("width")]
    [JsonRequired]
    public int Width { get; set; }

    /// <summary>
    /// Video height as defined by the sender
    /// </summary>
    [JsonPropertyName("height")]
    [JsonRequired]
    public int Height { get; set; }

    /// <summary>
    /// Duration of the video in seconds as defined by the sender
    /// </summary>
    [JsonPropertyName("duration")]
    [JsonRequired]
    public int Duration { get; set; }

    /// <summary>
    /// Optional. Video thumbnail
    /// </summary>
    [JsonPropertyName("thumbnail")]
    public PhotoSize? Thumbnail { get; set; }

    /// <summary>
    /// Optional. Available sizes of the cover of the video in the message
    /// </summary>
    [JsonPropertyName("cover")]
    public IEnumerable<PhotoSize>? Cover { get; set; }

    /// <summary>
    /// Optional. Timestamp in seconds from which the video will play in the message
    /// </summary>
    [JsonPropertyName("start_timestamp")]
    public int? StartTimestamp { get; set; }

    /// <summary>
    /// Optional. List of available qualities of the video
    /// </summary>
    [JsonPropertyName("qualities")]
    public IEnumerable<VideoQuality>? Qualities { get; set; }

    /// <summary>
    /// Optional. Original filename as defined by the sender
    /// </summary>
    [JsonPropertyName("file_name")]
    public string? FileName { get; set; }

    /// <summary>
    /// Optional. MIME type of the file as defined by the sender
    /// </summary>
    [JsonPropertyName("mime_type")]
    public string? MimeType { get; set; }

    /// <summary>
    /// Optional. File size in bytes. It can be bigger than 2^31 and some programming languages may have
    /// difficulty/silent defects in interpreting it. But it has at most 52 significant bits, so a signed 64-bit
    /// integer or double-precision float type is safe for storing this value.
    /// </summary>
    [JsonPropertyName("file_size")]
    public long? FileSize { get; set; }
}
