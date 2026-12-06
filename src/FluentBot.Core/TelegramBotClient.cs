using FluentBot.Core.Configuration;
using FluentBot.Core.Exceptions;
using FluentBot.Core.Polling;
using FluentBot.Core.Requests;

namespace FluentBot.Core;

public class TelegramBotClient : ITelegramBotClient
{
    private readonly HttpClient httpClient;
	private readonly TelegramBotOptions options;
	private readonly PollingHandler pollingHandler;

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

		pollingHandler = new(this, options);
	}

	public PollingHandler PollingHandler => pollingHandler;

	public async Task<HttpResponseMessage> SendRequest(IRequest request, CancellationToken cancellationToken = default)
	{
        var url = $"{options.ApiUrl}bot{options.ApiToken}/{request.MethodName}";
		HttpRequestMessage requestMessage;

        try
        {
            requestMessage = new HttpRequestMessage(request.Method, url)
            {
                Content = request.ToHttpContent(BotJsonOptions.Options)
            };
        }
		catch (Exception ex)
		{

			throw;
		}

        HttpResponseMessage responseMessage;

        try
        {
            responseMessage = await httpClient.SendAsync(requestMessage, cancellationToken);
        }
        catch (Exception)
        {

            throw;
        }

		var requestString = await requestMessage.Content.ReadAsStringAsync();
		var responseString = await responseMessage.Content.ReadAsStringAsync();

		return responseMessage;
    }

	public async Task<TResult?> SendRequest<TResult>(IRequest request, CancellationToken cancellationToken = default)
	{
		var responseMessage = await SendRequest(request, cancellationToken);

		try
        {
            responseMessage.EnsureSuccessStatusCode();
        }
		catch (HttpRequestException ex)
		{
			var result = await responseMessage.Content.ReadFromJsonAsync<RequestResult>();

			if (result != null)
			{
				throw new RequestException(result.Description, ex);
			}
			throw;
		}

		var requestResult =  await responseMessage.Content.ReadFromJsonAsync<RequestResult<TResult>>();

		if (requestResult == null)
		{
			return default;
		}

		return requestResult.Result;
	}
}
