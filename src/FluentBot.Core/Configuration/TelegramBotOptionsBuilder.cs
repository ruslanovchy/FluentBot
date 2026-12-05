namespace FluentBot.Core.Configuration;

public class TelegramBotOptionsBuilder
{
    private string apiUrl = "https://api.telegram.org/";
    private string apiToken = string.Empty;

    public TelegramBotOptionsBuilder UseApiToken(string apiToken)
    {
        this.apiToken = apiToken;
        return this;
    }

    public TelegramBotOptionsBuilder UseApiUrl(string apiUrl)
    {
        this.apiUrl = apiUrl.TrimEnd('/') + '/';
        return this;
    }

    public TelegramBotOptions Build()
    {
        return new TelegramBotOptions
        {
            ApiToken = apiToken,
        };
    }
}
