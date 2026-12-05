using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents one size of a photo or a file / sticker thumbnail.
/// </summary>
public class PhotoSize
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
    /// Photo width
    /// </summary>
    [JsonPropertyName("width")]
    [JsonRequired]
    public int Width { get; set; }

    /// <summary>
    /// Photo height
    /// </summary>
    [JsonPropertyName("height")]
    [JsonRequired]
    public int Height { get; set; }

    /// <summary>
    /// Optional. File size in bytes
    /// </summary>
    [JsonPropertyName("file_size")]
    public int? FileSize { get; set; }
}
