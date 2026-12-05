using FluentBot.Core.Requests;

namespace FluentBot.Core.Methods;

public static class TelegramBotClientConfiguration
{
    extension(ITelegramBotClient client)
    {
        public async Task SetWebhook(string url, string[] allowedUpdates, string secretToken)
        {
            
        }
    }
}
