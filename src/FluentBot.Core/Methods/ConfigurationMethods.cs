using FluentBot.Core.Enums;
using FluentBot.Core.Requests;
using FluentBot.Core.Types;
using System.Numerics;
using System.Reflection.Metadata;

namespace FluentBot.Core.Methods;

public static class ConfigurationMethods
{
    /// <summary>
    /// A simple method for testing your bot's authentication token. 
    /// Requires no parameters. Returns information about the bot in the form of a BotFullInfo object.
    /// </summary>
    public static async Task<BotFullInfo?> GetMe(this ITelegramBotClient client,
        CancellationToken cancellationToken = default)
    {
        var request = new GetMeRequest();
        var response = await client.SendRequest<BotFullInfo>(request, cancellationToken);

        return response;
    }

    /// <summary>
    /// Use this method to specify a URL and receive incoming updates via an outgoing webhook. Whenever there is an update for the bot, we will send an HTTPS POST request to the specified URL, containing a JSON-serialized Update. In case of an unsuccessful request (a request with response HTTP status code different from 2XY), we will repeat the request and give up after a reasonable number of attempts. Returns True on success.
    /// </summary>
    /// <param name="url">HTTPS URL to send updates to. Use an empty string to remove webhook integration.</param>
    /// <param name="ipAddress">The fixed IP address which will be used to send webhook requests instead of the IP address resolved through DNS</param>
    /// <param name="maxConnections">The maximum allowed number of simultaneous HTTPS connections to the webhook for update delivery, 1-100. Defaults to 40. Use lower values to limit the load on your bot's server, and higher values to increase your bot's throughput.</param>
    /// <param name="allowedUpdates">A JSON-serialized list of the update types you want your bot to receive. For example, specify ["message", "edited_channel_post", "callback_query"] to only receive updates of these types. See Update for a complete list of available update types. Specify an empty list to receive all update types except chat_member, message_reaction, and message_reaction_count (default). If not specified, the previous setting will be used. Please note that this parameter doesn't affect updates created before the call to setWebhook, so unwanted updates may be received for a short period of time.</param>
    /// <param name="dropPendingUpdates">Pass True to drop all pending updates</param>
    /// <param name="secretToken">A secret token to be sent in a header “X-Telegram-Bot-Api-Secret-Token” in every webhook request, 1-256 characters. Only characters A-Z, a-z, 0-9, _ and - are allowed. The header is useful to ensure that the request comes from a webhook set by you.</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public static async Task SetWebhook(
        this ITelegramBotClient client, 
        string url,
        string? ipAddress = default,
        int maxConnections = default,
        UpdateType[]? allowedUpdates = default,
        bool dropPendingUpdates = default,
        string? secretToken = default,
        CancellationToken cancellationToken = default)
    {
        var request = new SetWebhookRequest()
        {
            Url = url,
            IpAddress = ipAddress,
            MaxConnections = maxConnections,
            AllowedUpdates = allowedUpdates,
            DropPendingUpdates = dropPendingUpdates,
            SecretToken = secretToken
        };

        await client.SendRequest(request, cancellationToken);
    }

    /// <summary>
    /// Use this method to remove webhook integration if you decide to switch back to getUpdates. Returns True on success.
    /// </summary>
    /// <param name="dropPendingUpdates">Pass True to drop all pending updates</param>
    public static async Task DeleteWebhook(this ITelegramBotClient client,
        bool? dropPendingUpdates = null,
        CancellationToken cancellationToken = default)
    {
        await client.SendRequest(new DeleteWebhookRequest()
        {
            DropPendingUpdates = dropPendingUpdates
        }, cancellationToken);
    }
}
