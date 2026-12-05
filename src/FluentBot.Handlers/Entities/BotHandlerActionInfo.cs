using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace FluentBot.Handlers.Entities;

public class BotHandlerActionInfo(string command, ObjectFactory handlerFactory, Type handlerType, MethodInfo method, ParameterInfo[] parameters)
{
    public string Command { get; set; } = command;

    public ObjectFactory HandlerFactory { get; set; } = handlerFactory;

    public Type HandlerType { get; set; } = handlerType;

    public MethodInfo Method { get; set; } = method;

    public ParameterInfo[] Parameters { get; set; } = parameters;
}
