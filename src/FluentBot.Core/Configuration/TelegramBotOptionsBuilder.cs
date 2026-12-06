namespace FluentBot.Core.Configuration;

public class TelegramBotOptionsBuilder
{
    private string apiUrl = "https://api.telegram.org/";
    private string apiToken = string.Empty;
    private int pollingSeconds = 30;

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

    public TelegramBotOptionsBuilder UsePollingSeconds(int seconds)
    {
        pollingSeconds = seconds;
        return this;
    }

    public TelegramBotOptions Build()
    {
        return new TelegramBotOptions
        {
            ApiToken = apiToken,
            ApiUrl = apiUrl,
            PollingSeconds = pollingSeconds
        };
    }
}
