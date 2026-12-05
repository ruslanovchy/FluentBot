using FluentBot.Handlers.Entities;

namespace FluentBot.Handlers.Services;

public interface IHandlersService
{
    IEnumerable<Type> GetAllHandlerTypesFromAssembly();
    List<BotHandlerActionInfo> GetAllActions();
}