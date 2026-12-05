using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<RichBlockType>))]
public enum RichBlockType
{
    [EnumMember(Value = "paragraph")]
    [JsonStringEnumMemberName("paragraph")]
    Paragraph,

    [EnumMember(Value = "heading")]
    [JsonStringEnumMemberName("heading")]
    Heading,

    [EnumMember(Value = "pre")]
    [JsonStringEnumMemberName("pre")]
    Pre,

    [EnumMember(Value = "footer")]
    [JsonStringEnumMemberName("footer")]
    Footer,

    [EnumMember(Value = "divider")]
    [JsonStringEnumMemberName("divider")]
    Divider,

    [EnumMember(Value = "mathematical_expression")]
    [JsonStringEnumMemberName("mathematical_expression")]
    MathematicalExpression,

    [EnumMember(Value = "anchor")]
    [JsonStringEnumMemberName("anchor")]
    Anchor,

    [EnumMember(Value = "list")]
    [JsonStringEnumMemberName("list")]
    List,

    [EnumMember(Value = "blockquote")]
    [JsonStringEnumMemberName("blockquote")]
    Blockquote,

    [EnumMember(Value = "expandable_blockquote")]
    [JsonStringEnumMemberName("expandable_blockquote")]
    ExpandableBlockquote,

    [EnumMember(Value = "pullquote")]
    [JsonStringEnumMemberName("pullquote")]
    Pullquote,

    [EnumMember(Value = "collage")]
    [JsonStringEnumMemberName("collage")]
    Collage,

    [EnumMember(Value = "slideshow")]
    [JsonStringEnumMemberName("slideshow")]
    Slideshow,

    [EnumMember(Value = "table")]
    [JsonStringEnumMemberName("table")]
    Table,

    [EnumMember(Value = "details")]
    [JsonStringEnumMemberName("details")]
    Details,

    [EnumMember(Value = "map")]
    [JsonStringEnumMemberName("map")]
    Map,

    [EnumMember(Value = "buttons")]
    [JsonStringEnumMemberName("buttons")]
    Buttons,

    [EnumMember(Value = "animation")]
    [JsonStringEnumMemberName("animation")]
    Animation,

    [EnumMember(Value = "audio")]
    [JsonStringEnumMemberName("audio")]
    Audio,

    [EnumMember(Value = "document")]
    [JsonStringEnumMemberName("document")]
    Document,

    [EnumMember(Value = "photo")]
    [JsonStringEnumMemberName("photo")]
    Photo,

    [EnumMember(Value = "video")]
    [JsonStringEnumMemberName("video")]
    Video,

    [EnumMember(Value = "voice_note")]
    [JsonStringEnumMemberName("voice_note")]
    VoiceNote,

    [EnumMember(Value = "thinking")]
    [JsonStringEnumMemberName("thinking")]
    Thinking
}