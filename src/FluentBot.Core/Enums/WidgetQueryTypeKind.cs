using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<WidgetQueryTypeKind>))]
public enum WidgetQueryTypeKind
{
    [EnumMember(Value = "data")]
    [JsonStringEnumMemberName("data")]
    Data,

    [EnumMember(Value = "sign_data")]
    [JsonStringEnumMemberName("sign_data")]
    SignData,

    [EnumMember(Value = "sent_transaction")]
    [JsonStringEnumMemberName("sent_transaction")]
    SentTransaction
}