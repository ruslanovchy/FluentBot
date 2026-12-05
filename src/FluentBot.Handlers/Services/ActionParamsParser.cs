using FluentBot.Core.Types;
using FluentBot.Handlers.Entities;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using System.Reflection;

namespace FluentBot.Handlers.Services;

public class ActionParamsParser : IActionParamsParser
{
    public object?[] BindParameters(
        ParameterInfo[] parameters,
        IServiceProvider scopedProvider,
        Update update,
        string[] actionArgs)
    {
        var isService = scopedProvider.GetRequiredService<IServiceProviderIsService>();
        object?[] args = new object[parameters.Length];

        var actionArgsPool = new BotHandlerActionArgsPool(actionArgs);

        for (int i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            var parameterType = parameter.ParameterType;

            if (parameterType == null)
                continue;

            if (parameterType == update.GetType())
                args[i] = update;
            else if (parameterType == update.CallbackQuery?.GetType())
                args[i] = update.CallbackQuery;
            else if (parameterType == update.Message?.GetType())
                args[i] = update.Message;
            else if (isService.IsService(parameterType))
                args[i] = scopedProvider.GetRequiredService(parameterType);
            else if (parameterType == typeof(int))
                args[i] = actionArgsPool.TakeInt();
            else if (parameterType == typeof(string))
                args[i] = actionArgsPool.TakeString() ?? string.Empty;
            else
                args[i] = ParseToObject(parameterType, actionArgs);
        }

        return args;
    }

    public object? ParseToObject(Type type, string[] args)
    {
        List<KeyValuePair<string, string>> pairs = [.. args
            .Where(a => a.Contains('='))
            .Select(a => a.Split('='))
            .Where(s => s.Length >= 2)
            .Select(s => new KeyValuePair<string, string>(s[0], s[1]))];

        JObject jobject = [];

        foreach (var pair in pairs)
        {
            jobject[pair.Key] = pair.Value;
        }

        return jobject.ToObject(type);
    }
}
