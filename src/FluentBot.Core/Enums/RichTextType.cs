using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<RichTextType>))]
public enum RichTextType
{
    [EnumMember(Value = "bold")]
    [JsonStringEnumMemberName("bold")]
    Bold,

    [EnumMember(Value = "italic")]
    [JsonStringEnumMemberName("italic")]
    Italic,

    [EnumMember(Value = "underline")]
    [JsonStringEnumMemberName("underline")]
    Underline,

    [EnumMember(Value = "strikethrough")]
    [JsonStringEnumMemberName("strikethrough")]
    Strikethrough,

    [EnumMember(Value = "spoiler")]
    [JsonStringEnumMemberName("spoiler")]
    Spoiler,

    [EnumMember(Value = "date_time")]
    [JsonStringEnumMemberName("date_time")]
    DateTime,

    [EnumMember(Value = "text_mention")]
    [JsonStringEnumMemberName("text_mention")]
    TextMention,

    [EnumMember(Value = "subscript")]
    [JsonStringEnumMemberName("subscript")]
    Subscript,

    [EnumMember(Value = "superscript")]
    [JsonStringEnumMemberName("superscript")]
    Superscript,

    [EnumMember(Value = "marked")]
    [JsonStringEnumMemberName("marked")]
    Marked,

    [EnumMember(Value = "code")]
    [JsonStringEnumMemberName("code")]
    Code,

    [EnumMember(Value = "custom_emoji")]
    [JsonStringEnumMemberName("custom_emoji")]
    CustomEmoji,

    [EnumMember(Value = "mathematical_expression")]
    [JsonStringEnumMemberName("mathematical_expression")]
    MathematicalExpression,

    [EnumMember(Value = "url")]
    [JsonStringEnumMemberName("url")]
    Url,

    [EnumMember(Value = "email_address")]
    [JsonStringEnumMemberName("email_address")]
    EmailAddress,

    [EnumMember(Value = "phone_number")]
    [JsonStringEnumMemberName("phone_number")]
    PhoneNumber,

    [EnumMember(Value = "bank_card_number")]
    [JsonStringEnumMemberName("bank_card_number")]
    BankCardNumber,

    [EnumMember(Value = "ton_address")]
    [JsonStringEnumMemberName("ton_address")]
    TonAddress,

    [EnumMember(Value = "mention")]
    [JsonStringEnumMemberName("mention")]
    Mention,

    [EnumMember(Value = "hashtag")]
    [JsonStringEnumMemberName("hashtag")]
    Hashtag,

    [EnumMember(Value = "cashtag")]
    [JsonStringEnumMemberName("cashtag")]
    Cashtag,

    [EnumMember(Value = "bot_command")]
    [JsonStringEnumMemberName("bot_command")]
    BotCommand,

    [EnumMember(Value = "button")]
    [JsonStringEnumMemberName("button")]
    Button,

    [EnumMember(Value = "anchor")]
    [JsonStringEnumMemberName("anchor")]
    Anchor,

    [EnumMember(Value = "anchor_link")]
    [JsonStringEnumMemberName("anchor_link")]
    AnchorLink,

    [EnumMember(Value = "reference")]
    [JsonStringEnumMemberName("reference")]
    Reference,

    [EnumMember(Value = "reference_link")]
    [JsonStringEnumMemberName("reference_link")]
    ReferenceLink
}