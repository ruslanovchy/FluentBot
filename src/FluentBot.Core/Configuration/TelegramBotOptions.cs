namespace FluentBot.Core.Configuration;

public class TelegramBotOptions
{
    /// <summary>
    /// Url of telegram api server. If you use your own api server you need to configure this field.
    /// </summary>
    public string ApiUrl { get; set; } = "https://api.telegram.org/";

    /// <summary>
    /// Api token of bot. You can get your bot's api token in BotFather bot.
    /// </summary>
    public string ApiToken { get; set; } = string.Empty;

    /// <summary>
    /// Seconds between polling requests.
    /// </summary>
    public int PollingSeconds { get; set; } = 30;
}
