using FluentBot.Handlers.Configuration;
using FluentBot.Handlers.Configuration.Options;
using FluentBot.Handlers.Services;
using FluentBot.Core;
using FluentBot.Core.Types;
using FluentBot.Core.Methods;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FluentBot.Handlers;

public static class MappingExtension
{
    public static IServiceCollection AddBotHandlers(this IServiceCollection services, Action<HandlersConfigurationBuilder>? configure = null)
    {
        var configurationBuilder = new HandlersConfigurationBuilder();
        configure?.Invoke(configurationBuilder);

        var configuration = configurationBuilder.Build();

        services.AddSingleton(configuration);
        services.AddSingleton<IActionParamsParser, ActionParamsParser>();
        services.AddSingleton<IHandlersService, HandlersService>();
        services.AddSingleton<IBotHandlerDispatcher, BotHandlerDispatcher>();

        return services;
    }

    public static IEndpointRouteBuilder MapBotHandlers(this IEndpointRouteBuilder builder, string pattern = "/bot", string setWebhookPattern = "/set-webhook")
    {
        var dispatcher = builder.ServiceProvider.GetRequiredService<IBotHandlerDispatcher>();

        builder.MapGet(setWebhookPattern, async (ITelegramBotClient bot, IOptions<BotOptions> options) =>
        {
            var webHookUrl = options.Value.WebHookUrl;
            var secretToken = options.Value.SecretToken;

            await bot.SetWebhook(
                url: webHookUrl,
                allowedUpdates: [],
                secretToken: secretToken
            );

            return Results.Ok($"Webhook registered to {webHookUrl}");
        });

        builder.MapPost(pattern, async (
            HttpRequest request,
            [FromBody] Update update,
            ITelegramBotClient bot,
            ILogger<IEndpointRouteBuilder> logger,
            IOptions<BotOptions> botOptions) =>
        {
            var incomingSecret = request.Headers["X-Telegram-Bot-Api-Secret-Token"].ToString();
            if (incomingSecret != botOptions.Value.SecretToken)
            {
                return Results.Unauthorized();
            }

            await dispatcher.DispatchAsync(update);
            return Results.Ok();
        });

        return builder;
    }
}
