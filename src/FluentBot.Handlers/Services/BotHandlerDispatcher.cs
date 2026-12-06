using FluentBot.Core;
using FluentBot.Core.Types;
using FluentBot.Handlers.Configuration;
using FluentBot.Handlers.Entities;
using FluentBot.Handlers.Handler;
using Microsoft.Extensions.DependencyInjection;

namespace FluentBot.Handlers.Services;

public class BotHandlerDispatcher : IBotHandlerDispatcher
{
    private readonly Dictionary<string, BotHandlerActionInfo> routes = [];
    private readonly IServiceProvider serviceProvider;
    private readonly IActionParamsParser paramsParser;
    private readonly HandlersConfiguration configs;

    public BotHandlerDispatcher(
        IHandlersService handlersService,
        IServiceProvider serviceProvider,
        IActionParamsParser paramsParser,
        HandlersConfiguration configs)
    {
        this.serviceProvider = serviceProvider;
        this.paramsParser = paramsParser;
        this.configs = configs;
        var descriptors = handlersService.GetAllActions();

        foreach (var descriptor in descriptors)
        {
            routes.Add(descriptor.Command.TrimStart('/'), descriptor);
        }
    }

    public async Task<bool> DispatchAsync(Update update)
    {
        (BotHandlerActionInfo? action, string[] actionArgs) = update switch
        {
            { Message.Text: { } text } => GetActionDescriptorByMessage(text),
            { CallbackQuery.Data: { } data } => GetActionDescriptorByCallback(data),
            _ => (null, [])
        };

        if (action is null)
        {
            return false;
        }

        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        var handlerInstance = action.HandlerFactory(scope.ServiceProvider, arguments: null) as UpdateHandler ?? throw new Exception("Cannot construct handler.");

        handlerInstance.Update = update;
        handlerInstance.Message = update.Message;
        handlerInstance.CallbackQuery = update.CallbackQuery;
        handlerInstance.Client = serviceProvider.GetRequiredService<ITelegramBotClient>();

        try
        {
            object?[] args = paramsParser.BindParameters(action.Parameters, scope.ServiceProvider, update, actionArgs);

            action.Method.Invoke(handlerInstance, args);
        }
        catch (Exception)
        {

            throw;
        }

        return true;
    }

    private (BotHandlerActionInfo? info, string[] args) GetActionDescriptorByMessage(string message)
    {
        var command = message.Split(' ').FirstOrDefault();
        if (string.IsNullOrEmpty(command))
        {
            return (null, []);
        }

        command = command.TrimStart('/');

        if (!routes.TryGetValue(command, out var descriptor))
        {
            return (null, []);
        }

        return (descriptor, []);
    }

    private (BotHandlerActionInfo? info, string[] args) GetActionDescriptorByCallback(string data)
    {
        var dataParams = data.Split(configs.ColonChar);

        if (dataParams.Length == 0)
        {
            return (null, []);
        }

        var command = dataParams[0];

        if (!routes.TryGetValue(command, out var descriptor))
        {
            return (null, []);
        }

        return (descriptor, dataParams[1..]);
    }
}
