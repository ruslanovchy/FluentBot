using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about the quoted part of a message that is replied to by the given
/// message.
/// </summary>
public class TextQuote
{
    /// <summary>
    /// Text of the quoted part of a message that is replied to by the given message; may be empty if the quote
    /// was chosen from a rich message
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public string Text { get; set; } = null!;

    /// <summary>
    /// Optional. Special entities that appear in the quote. Currently, only bold , italic , underline ,
    /// strikethrough , spoiler , custom_emoji , and date_time entities are kept in quotes.
    /// </summary>
    [JsonPropertyName("entities")]
    public IEnumerable<MessageEntity>? Entities { get; set; }

    /// <summary>
    /// Optional. Rich text of the quote if it was chosen from a rich message . May contain only plain text,
    /// RichTextBold , RichTextItalic , RichTextUnderline , RichTextStrikethrough , RichTextSpoiler ,
    /// RichTextSubscript , RichTextSuperscript , RichTextDateTime , RichTextCustomEmoji ,
    /// RichTextMathematicalExpression , and arrays of them.
    /// </summary>
    [JsonPropertyName("rich_texts")]
    public IEnumerable<RichText>? RichTexts { get; set; }

    /// <summary>
    /// Approximate quote position in the original message in UTF-16 code units as specified by the sender. For
    /// quotes from rich messages, it is the position in the text formed by joining plain texts of all quotable
    /// texts of the message, separated by line feeds.
    /// </summary>
    [JsonPropertyName("position")]
    [JsonRequired]
    public int Position { get; set; }

    /// <summary>
    /// Optional. True , if the quote was chosen manually by the message sender. Otherwise, the quote was added
    /// automatically by the server.
    /// </summary>
    [JsonPropertyName("is_manual")]
    public bool? IsManual { get; set; }
}
