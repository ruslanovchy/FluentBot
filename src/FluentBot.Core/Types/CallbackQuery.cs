namespace FluentBot.Core.Types;

public class CallbackQuery
{
    public string Data { get; set; } = string.Empty;

    public Message Message { get; set; }
}
