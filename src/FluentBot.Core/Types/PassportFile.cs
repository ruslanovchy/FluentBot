using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a file uploaded to Telegram Passport. Currently all Telegram Passport files are in
/// JPEG format when decrypted and don't exceed 10MB.
/// </summary>
public class PassportFile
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
    /// File size in bytes
    /// </summary>
    [JsonPropertyName("file_size")]
    [JsonRequired]
    public int FileSize { get; set; }

    /// <summary>
    /// Unix time when the file was uploaded
    /// </summary>
    [JsonPropertyName("file_date")]
    [JsonRequired]
    public int FileDate { get; set; }
}
