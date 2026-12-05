using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a service message about a new forum topic created in the chat.
/// </summary>
public class ForumTopicCreated
{
    /// <summary>
    /// Name of the topic
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Color of the topic icon in RGB format
    /// </summary>
    [JsonPropertyName("icon_color")]
    [JsonRequired]
    public int IconColor { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the custom emoji shown as the topic icon
    /// </summary>
    [JsonPropertyName("icon_custom_emoji_id")]
    public string? IconCustomEmojiId { get; set; }

    /// <summary>
    /// Optional. True , if the name of the topic wasn't specified explicitly by its creator and likely needs to
    /// be changed by the bot
    /// </summary>
    [JsonPropertyName("is_name_implicit")]
    public bool? IsNameImplicit { get; set; }
}
