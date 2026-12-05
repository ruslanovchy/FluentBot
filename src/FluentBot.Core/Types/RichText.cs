using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a rich formatted text. Currently, it can be either a String for plain text, an
/// Array of RichText , or any of the following types:
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RichTextBold), "bold")]
[JsonDerivedType(typeof(RichTextItalic), "italic")]
[JsonDerivedType(typeof(RichTextUnderline), "underline")]
[JsonDerivedType(typeof(RichTextStrikethrough), "strikethrough")]
[JsonDerivedType(typeof(RichTextSpoiler), "spoiler")]
[JsonDerivedType(typeof(RichTextDateTime), "date_time")]
[JsonDerivedType(typeof(RichTextTextMention), "text_mention")]
[JsonDerivedType(typeof(RichTextSubscript), "subscript")]
[JsonDerivedType(typeof(RichTextSuperscript), "superscript")]
[JsonDerivedType(typeof(RichTextMarked), "marked")]
[JsonDerivedType(typeof(RichTextCode), "code")]
[JsonDerivedType(typeof(RichTextCustomEmoji), "custom_emoji")]
[JsonDerivedType(typeof(RichTextMathematicalExpression), "mathematical_expression")]
[JsonDerivedType(typeof(RichTextUrl), "url")]
[JsonDerivedType(typeof(RichTextEmailAddress), "email_address")]
[JsonDerivedType(typeof(RichTextPhoneNumber), "phone_number")]
[JsonDerivedType(typeof(RichTextBankCardNumber), "bank_card_number")]
[JsonDerivedType(typeof(RichTextTonAddress), "ton_address")]
[JsonDerivedType(typeof(RichTextMention), "mention")]
[JsonDerivedType(typeof(RichTextHashtag), "hashtag")]
[JsonDerivedType(typeof(RichTextCashtag), "cashtag")]
[JsonDerivedType(typeof(RichTextBotCommand), "bot_command")]
[JsonDerivedType(typeof(RichTextButton), "button")]
[JsonDerivedType(typeof(RichTextAnchor), "anchor")]
[JsonDerivedType(typeof(RichTextAnchorLink), "anchor_link")]
[JsonDerivedType(typeof(RichTextReference), "reference")]
[JsonDerivedType(typeof(RichTextReferenceLink), "reference_link")]
public abstract class RichText
{
    /// <summary>
    /// Type of the rich text.
    /// </summary>
    [JsonPropertyName("type")]
    public abstract RichTextType Type { get; }
}
