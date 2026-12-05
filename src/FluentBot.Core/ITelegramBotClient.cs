using FluentBot.Core.Requests;

namespace FluentBot.Core;

public interface ITelegramBotClient
{
    Task<TResult?> SendRequest<TResult>(IRequest request);
    Task<HttpResponseMessage> SendRequest(IRequest request);
}
