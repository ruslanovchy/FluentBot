using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the type of a query from a widget. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(WidgetQueryTypeData), "data")]
[JsonDerivedType(typeof(WidgetQueryTypeSignData), "sign_data")]
[JsonDerivedType(typeof(WidgetQueryTypeSentTransaction), "sent_transaction")]
public abstract class WidgetQueryType
{
    /// <summary>
    /// Type of the query
    /// </summary>
    [JsonPropertyName("type")]
    public abstract WidgetQueryTypeKind Type { get; }
}
