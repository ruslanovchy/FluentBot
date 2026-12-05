using FluentBot.Core.Configuration;
using FluentBot.Core.Requests;

namespace FluentBot.Core;

public class TelegramBotClient : ITelegramBotClient
{
    private readonly HttpClient httpClient;
	private readonly TelegramBotOptions options;

	public TelegramBotClient(Action<TelegramBotOptionsBuilder> configure)
	{
		var optionsBuilder = new TelegramBotOptionsBuilder();
		configure?.Invoke(optionsBuilder);
		options = optionsBuilder.Build();

		if (string.IsNullOrEmpty(options.ApiToken))
		{
			throw new Exception("Invalid api token. Api token must not be null or empty.");
		}

		httpClient = new HttpClient();
	}

	public async Task<HttpResponseMessage> SendRequest(IRequest request)
	{
        var url = $"{options.ApiUrl}bot{options.ApiToken}/{request.MethodUrl}";
        var requestMessage = new HttpRequestMessage(request.Method, url);

        HttpResponseMessage responseMessage;

        try
        {
            responseMessage = await httpClient.SendAsync(requestMessage);
        }
        catch (Exception)
        {

            throw;
        }

		return responseMessage;
    }

	public async Task<TResult?> SendRequest<TResult>(IRequest request)
	{
		var responseMessage = await SendRequest(request);

		responseMessage.EnsureSuccessStatusCode();

		return await responseMessage.Content.ReadFromJsonAsync<TResult>();
	}
}
