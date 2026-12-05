namespace FluentBot.Handlers.Configuration.Options;

public class BotOptions
{
    public string ApiToken { get; set; } = null!;

    public string WebHookUrl { get; set; } = null!;

    public string SecretToken { get; set; } = null!;
}
