using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A block with a mathematical expression in LaTeX format, corresponding to the custom HTML tag
/// &lt;tg-math-block&gt; .
/// </summary>
public class RichBlockMathematicalExpression : RichBlock
{
    /// <summary>
    /// Type of the block, always “mathematical_expression”
    /// </summary>
    [JsonIgnore]
    public override RichBlockType Type => RichBlockType.MathematicalExpression;

    /// <summary>
    /// The mathematical expression in LaTeX format
    /// </summary>
    [JsonPropertyName("expression")]
    [JsonRequired]
    public string Expression { get; set; } = null!;
}
