using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an inline keyboard that appears right next to the message it belongs to.
/// </summary>
public class InlineKeyboardMarkup
{
    public InlineKeyboardMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> keyboard)
    {
        InlineKeyboard = keyboard;
    }

    /// <summary>
    /// Array of button rows, each represented by an Array of InlineKeyboardButton objects
    /// </summary>
    [JsonPropertyName("inline_keyboard")]
    [JsonRequired]
    public IEnumerable<IEnumerable<InlineKeyboardButton>> InlineKeyboard { get; set; } = [];

    /// <summary>
    /// Optional. Pass True if the reply interface must be shown to the user, as if they had manually selected
    /// the bot's message and tapped 'Reply'. The value of the field can't be changed when the inline keyboard is
    /// edited.
    /// </summary>
    [JsonPropertyName("force_reply")]
    public bool? ForceReply { get; set; }
}
