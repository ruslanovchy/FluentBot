using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a video file of a specific quality.
/// </summary>
public class VideoQuality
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
    /// Video width
    /// </summary>
    [JsonPropertyName("width")]
    [JsonRequired]
    public int Width { get; set; }

    /// <summary>
    /// Video height
    /// </summary>
    [JsonPropertyName("height")]
    [JsonRequired]
    public int Height { get; set; }

    /// <summary>
    /// Codec that was used to encode the video, for example, “h264”, “h265”, or “av01”
    /// </summary>
    [JsonPropertyName("codec")]
    [JsonRequired]
    public string Codec { get; set; } = null!;

    /// <summary>
    /// Optional. File size in bytes. It can be bigger than 2^31 and some programming languages may have
    /// difficulty/silent defects in interpreting it. But it has at most 52 significant bits, so a signed 64-bit
    /// integer or double-precision float type is safe for storing this value.
    /// </summary>
    [JsonPropertyName("file_size")]
    public long? FileSize { get; set; }
}
