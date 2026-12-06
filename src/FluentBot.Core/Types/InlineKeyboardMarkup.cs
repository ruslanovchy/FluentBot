using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an inline keyboard that appears right next to the message it belongs to.
/// </summary>
public class InlineKeyboardMarkup : ReplyKeyboardMarkup
{
    [JsonConstructor]
    public InlineKeyboardMarkup()
    {
    }

    public InlineKeyboardMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> keyboard)
    {
        InlineKeyboard = keyboard;
    }

    /// <summary>
    /// Array of button rows, each represented by an Array of InlineKeyboardButton objects
    /// </summary>
    [JsonPropertyName("inline_keyboard")]
    public IEnumerable<IEnumerable<InlineKeyboardButton>> InlineKeyboard { get; set; } = [];
}
