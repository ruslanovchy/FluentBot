using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a community (a group of chats).
/// </summary>
public class Community
{
    /// <summary>
    /// Unique identifier for this community. This number may have more than 32 significant bits and some
    /// programming languages may have difficulty/silent defects in interpreting it. But it has at most 52
    /// significant bits, so a signed 64-bit integer or double-precision float type is safe for storing this
    /// identifier.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public long Id { get; set; }

    /// <summary>
    /// Name of the community
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;
}
