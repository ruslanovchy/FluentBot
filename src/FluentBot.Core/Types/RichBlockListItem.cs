using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// An item of a list.
/// </summary>
public class RichBlockListItem
{
    /// <summary>
    /// Label of the item
    /// </summary>
    [JsonPropertyName("label")]
    [JsonRequired]
    public string Label { get; set; } = null!;

    /// <summary>
    /// The content of the item
    /// </summary>
    [JsonPropertyName("blocks")]
    [JsonRequired]
    public IEnumerable<RichBlock> Blocks { get; set; } = [];

    /// <summary>
    /// Optional. True , if the item has a checkbox
    /// </summary>
    [JsonPropertyName("has_checkbox")]
    public bool? HasCheckbox { get; set; }

    /// <summary>
    /// Optional. True , if the item has a checked checkbox
    /// </summary>
    [JsonPropertyName("is_checked")]
    public bool? IsChecked { get; set; }

    /// <summary>
    /// Optional. For ordered lists, the numeric value of the item label
    /// </summary>
    [JsonPropertyName("value")]
    public int? Value { get; set; }

    /// <summary>
    /// Optional. For ordered lists, the type of the item label; must be one of “a” for lowercase letters, “A”
    /// for uppercase letters, “i” for lowercase Roman numerals, “I” for uppercase Roman numerals, or “1” for
    /// decimal numbers
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }
}
