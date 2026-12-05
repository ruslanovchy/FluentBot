using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents one special entity in a text message. For example, hashtags, usernames, URLs, etc.
/// </summary>
public class MessageEntity
{
    /// <summary>
    /// Type of the entity. Currently, can be “mention” ( @username ), “hashtag” ( #hashtag or
    /// #hashtag@chatusername ), “cashtag” ( $USD or $USD@chatusername ), “bot_command” ( /start@jobs_bot ),
    /// “url” ( https://telegram.org ), “email” ( do-not-reply@telegram.org ), “phone_number” ( +1-212-555-0123
    /// ), “bank_card_number” (bank card number), “ton_address” (address in the TON blockchain), “bold” ( bold
    /// text ), “italic” ( italic text ), “underline” (underlined text), “strikethrough” (strikethrough text),
    /// “spoiler” (spoiler message), “blockquote” (block quotation), “expandable_blockquote”
    /// (collapsed-by-default block quotation), “code” (monowidth string), “pre” (monowidth block), “text_link”
    /// (for clickable text URLs), “text_mention” (for users without usernames ), “custom_emoji” (for inline
    /// custom emoji stickers), or “date_time” (for formatted date and time).
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// Offset in UTF-16 code units to the start of the entity
    /// </summary>
    [JsonPropertyName("offset")]
    [JsonRequired]
    public int Offset { get; set; }

    /// <summary>
    /// Length of the entity in UTF-16 code units
    /// </summary>
    [JsonPropertyName("length")]
    [JsonRequired]
    public int Length { get; set; }

    /// <summary>
    /// Optional. For “text_link” only, URL that will be opened after the user taps on the text
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Optional. For “text_mention” only, the mentioned user
    /// </summary>
    [JsonPropertyName("user")]
    public User? User { get; set; }

    /// <summary>
    /// Optional. For “pre” only, the programming language of the entity text
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Optional. For “custom_emoji” only, unique identifier of the custom emoji. Use getCustomEmojiStickers to
    /// get full information about the sticker.
    /// </summary>
    [JsonPropertyName("custom_emoji_id")]
    public string? CustomEmojiId { get; set; }

    /// <summary>
    /// Optional. For “date_time” only, the Unix time associated with the entity
    /// </summary>
    [JsonPropertyName("unix_time")]
    public int? UnixTime { get; set; }

    /// <summary>
    /// Optional. For “date_time” only, the string that defines the formatting of the date and time. See
    /// date-time entity formatting for more details.
    /// </summary>
    [JsonPropertyName("date_time_format")]
    public string? DateTimeFormat { get; set; }
}
