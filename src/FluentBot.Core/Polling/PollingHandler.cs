using FluentBot.Core.Configuration;
using FluentBot.Core.Methods;
using FluentBot.Core.Types;

namespace FluentBot.Core.Polling;

public sealed class PollingHandler
{
    private readonly ITelegramBotClient client;
    private readonly TelegramBotOptions options;

    public PollingHandler(ITelegramBotClient client, TelegramBotOptions options)
    {
        this.client = client;
        this.options = options;
    }

    public event EventHandler<Update>? OnUpdate;

    public async Task StartPolling(Action<Update>? handle, CancellationToken cancellationToken = default)
    {
        long? offset = null;
        int delay = options.PollingSeconds < 10 ? 10 : options.PollingSeconds;

        while (!cancellationToken.IsCancellationRequested)
        {
            var updates = await client.GetUpdates(offset, cancellationToken: cancellationToken);

            foreach (var update in updates ?? [])
            {
                handle?.Invoke(update);
                OnUpdate?.Invoke(this, update);

                offset = update.UpdateId + 1;
            }

            await Task.Delay(delay, cancellationToken);
        }
    }
}
