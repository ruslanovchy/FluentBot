namespace FluentBot.Core.Types;

public class InlineKeyboardButton
{
    public InlineKeyboardButton(string text, string callbackData)
    {
        Text = text;
        CallBackData = callbackData;
    }

    public string? Text { get; set; }

    public string? CallBackData { get; set; }
}
