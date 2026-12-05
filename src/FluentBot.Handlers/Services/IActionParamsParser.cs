using FluentBot.Core.Types;
using System.Reflection;

namespace FluentBot.Handlers.Services
{
    public interface IActionParamsParser
    {
        object?[] BindParameters(ParameterInfo[] parameters, IServiceProvider scopedProvider, Update update, string[] actionArgs);
        object? ParseToObject(Type type, string[] args);
    }
}