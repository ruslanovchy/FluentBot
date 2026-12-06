using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Requests;

/// <summary>
/// Use this method to specify a URL and receive incoming updates via an outgoing webhook. 
/// Whenever there is an update for the bot, we will send an HTTPS POST request to the specified URL, containing a JSON-serialized Update. 
/// In case of an unsuccessful request (a request with response HTTP status code different from 2XY), we will repeat the request and give up after a reasonable number of attempts. 
/// Returns True on success.
/// </summary>
public class SetWebhookRequest : RequestBase
{
    public override HttpMethod Method => HttpMethod.Post;

    public override string MethodName => "setWebhook";

    /// <summary>
    /// HTTPS URL to send updates to. Use an empty string to remove webhook integration.
    /// </summary>
    [JsonPropertyName("url")]
    [JsonRequired]
    public string Url { get; set; } = null!;

    /// <summary>
    /// The fixed IP address which will be used to send webhook requests instead of the IP address resolved through DNS
    /// </summary>
    [JsonPropertyName("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>
    /// The maximum allowed number of simultaneous HTTPS connections to the webhook for update delivery, 1-100. Defaults to 40. Use lower values to limit the load on your bot's server, and higher values to increase your bot's throughput.
    /// </summary>
    [JsonPropertyName("max_connections")]
    public int MaxConnections { get; set; }

    /// <summary>
    /// A JSON-serialized list of the update types you want your bot to receive. For example, specify ["message", "edited_channel_post", "callback_query"] to only receive updates of these types. See Update for a complete list of available update types. Specify an empty list to receive all update types except chat_member, message_reaction, and message_reaction_count (default). If not specified, the previous setting will be used. Please note that this parameter doesn't affect updates created before the call to setWebhook, so unwanted updates may be received for a short period of time.
    /// </summary>
    [JsonPropertyName("allowed_updates")]
    public IEnumerable<UpdateType>? AllowedUpdates { get; set; }

    /// <summary>
    /// Pass True to drop all pending updates
    /// </summary>
    [JsonPropertyName("drop_pending_updates")]
    public bool DropPendingUpdates { get; set; }

    /// <summary>
    /// A secret token to be sent in a header “X-Telegram-Bot-Api-Secret-Token” in every webhook request, 1-256 characters. Only characters A-Z, a-z, 0-9, _ and - are allowed. The header is useful to ensure that the request comes from a webhook set by you.
    /// </summary>
    [JsonPropertyName("secret_token")]
    public string? SecretToken { get; set; }
}
