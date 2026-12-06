using FluentBot.Core.Polling;
using FluentBot.Core.Requests;

namespace FluentBot.Core;

public interface ITelegramBotClient
{
    /// <summary>
    /// Handler that will get updates every several seconds (can be configured in TelegramBotOptions.PollingSeconds)
    /// and handle them.
    /// </summary>
    PollingHandler PollingHandler { get; }

    Task<TResult?> SendRequest<TResult>(IRequest request, CancellationToken cancellationToken);
    Task<HttpResponseMessage> SendRequest(IRequest request, CancellationToken cancellationToken);
}
