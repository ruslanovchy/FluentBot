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
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// The expression in LaTeX format
    /// </summary>
    [JsonPropertyName("expression")]
    [JsonRequired]
    public string Expression { get; set; } = null!;
}
