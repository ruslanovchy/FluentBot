using FluentBot.Handlers.Attributes;
using FluentBot.Handlers.Entities;
using FluentBot.Handlers.Handler;
using FluentBot.Handlers.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace FluentBot.Handlers.Services;

public class HandlersService : IHandlersService
{
    public IEnumerable<Type> GetAllHandlerTypesFromAssembly()
    {
        var handlerBaseType = typeof(UpdateHandler);

        var allTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => !t.IsAbstract && t.IsSubclassOf(handlerBaseType));

        return allTypes;
    }

    public List<BotHandlerActionInfo> GetAllActions()
    {
        var commands = new List<string>();
        var handlerTypes = GetAllHandlerTypesFromAssembly();
        var resultList = new List<BotHandlerActionInfo>();

        foreach (var handlerType in handlerTypes)
        {
            resultList.AddRange(GetHandlerActionDescriptors(handlerType, commands));
        }

        return resultList;
    }

    private static List<BotHandlerActionInfo> GetHandlerActionDescriptors(Type handlerType, List<string> commands)
    {
        var handlerBaseType = typeof(UpdateHandler);

        ObjectFactory factory = ActivatorUtilities.CreateFactory(handlerType, Type.EmptyTypes);

        if (!handlerType.IsSubclassOf(handlerBaseType))
        {
            throw new ArgumentException($"Invalid {nameof(handlerType)}. Argument '{nameof(handlerType)}' must be subclass of BotHandler");
        }

        var resultList = new List<BotHandlerActionInfo>();

        var methods = handlerType.GetMethods();

        foreach (var method in methods)
        {
            var attributes = method.GetCustomAttributes<CommandAttribute>();

            if (!attributes.Any())
            {
                continue;
            }

            var parameters = method.GetParameters();

            foreach (var attribute in attributes)
            {
                var command = attribute.Command;
                if (commands.Contains(attribute.Command))
                {
                    throw new Exception($"Invalid bot action declaration. Command '{command}' already registered.");
                }

                resultList.Add(new BotHandlerActionInfo(command, factory, handlerType, method, parameters));
            }
        }

        return resultList;
    }
}
