namespace FluentBot.Core.Configuration;

public class TelegramBotOptions
{
    public string ApiUrl { get; set; } = "https://api.telegram.org/";
    public string ApiToken { get; set; } = string.Empty;
}
