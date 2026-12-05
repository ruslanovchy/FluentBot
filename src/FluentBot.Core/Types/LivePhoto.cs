using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a live photo.
/// </summary>
public class LivePhoto
{
    /// <summary>
    /// Optional. Available sizes of the corresponding static photo
    /// </summary>
    [JsonPropertyName("photo")]
    public IEnumerable<PhotoSize>? Photo { get; set; }

    /// <summary>
    /// Identifier for the video file, which can be used to download or reuse the file
    /// </summary>
    [JsonPropertyName("file_id")]
    [JsonRequired]
    public string FileId { get; set; } = null!;

    /// <summary>
    /// Unique identifier for the video file, which is supposed to be the same over time and for different bots.
    /// Can't be used to download or reuse the file.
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
