using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<BotCommandScopeType>))]
public enum BotCommandScopeType
{
    [EnumMember(Value = "default")]
    [JsonStringEnumMemberName("default")]
    Default,

    [EnumMember(Value = "all_private_chats")]
    [JsonStringEnumMemberName("all_private_chats")]
    AllPrivateChats,

    [EnumMember(Value = "all_group_chats")]
    [JsonStringEnumMemberName("all_group_chats")]
    AllGroupChats,

    [EnumMember(Value = "all_chat_administrators")]
    [JsonStringEnumMemberName("all_chat_administrators")]
    AllChatAdministrators,

    [EnumMember(Value = "chat")]
    [JsonStringEnumMemberName("chat")]
    Chat,

    [EnumMember(Value = "chat_administrators")]
    [JsonStringEnumMemberName("chat_administrators")]
    ChatAdministrators,

    [EnumMember(Value = "chat_member")]
    [JsonStringEnumMemberName("chat_member")]
    ChatMember
}
