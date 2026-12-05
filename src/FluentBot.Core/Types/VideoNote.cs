using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a video message .
/// </summary>
public class VideoNote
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
    /// Video width and height (diameter of the video message) as defined by the sender
    /// </summary>
    [JsonPropertyName("length")]
    [JsonRequired]
    public int Length { get; set; }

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
    /// Optional. File size in bytes
    /// </summary>
    [JsonPropertyName("file_size")]
    public int? FileSize { get; set; }
}
