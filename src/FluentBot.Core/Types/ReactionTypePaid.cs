using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// The reaction is paid.
/// </summary>
public class ReactionTypePaid : ReactionType
{
    /// <summary>
    /// Type of the reaction, always “paid”
    /// </summary>
    [JsonIgnore]
    public override ReactionTypeKind Type => ReactionTypeKind.Paid;
}
