namespace FluentBot.Core.Types;

public class InlineKeyboardMarkup
{
    public IEnumerable<IEnumerable<InlineKeyboardButton>> InlineKeyboard { get; set; }

    public InlineKeyboardMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> keyboard)
    {
        InlineKeyboard = keyboard;
    }
}
