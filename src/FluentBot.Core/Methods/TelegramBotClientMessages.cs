using FluentBot.Core.Requests;

namespace FluentBot.Core.Methods;

public static class TelegramBotClientMessages
{
    extension(ITelegramBotClient client)
    {
        public async Task<bool> GetMe()
        {
            var request = new GetMeRequest();
            var response = await client.SendRequest(request);

            return response.IsSuccessStatusCode;
        }
    }
}
