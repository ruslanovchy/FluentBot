using FluentBot.Core;
using FluentBot.Handlers.Configuration.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluentBot.Handlers.Configuration;

public static class BotClientRegistration
{
    private const string SectionName = "Bot";

    public static IServiceCollection AddBotClient(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(SectionName);
        var options = section.Get<BotOptions>() ?? throw new InvalidOperationException($"Section '{SectionName}' was not configured.");

        services.Configure<BotOptions>(section);

        services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(configure =>
        {
            configure.UseApiToken(options.ApiToken);
        }));

        return services;
    }
}
