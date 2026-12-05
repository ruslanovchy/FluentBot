using FluentBot.Core.Types;

namespace FluentBot.Handlers.Services
{
    public interface IBotHandlerDispatcher
    {
        Task<bool> DispatchAsync(Update update);
    }
}