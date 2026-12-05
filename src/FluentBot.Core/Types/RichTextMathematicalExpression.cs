using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A mathematical expression.
/// </summary>
public class RichTextMathematicalExpression : RichText
{
    /// <summary>
    /// Type of the rich text, always “mathematical_expression”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.MathematicalExpression;

    /// <summary>
    /// The expression in LaTeX format
    /// </summary>
    [JsonPropertyName("expression")]
    [JsonRequired]
    public string Expression { get; set; } = null!;
}
