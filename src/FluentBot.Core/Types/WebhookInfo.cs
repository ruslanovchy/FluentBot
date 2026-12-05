using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes the current status of a webhook.
/// </summary>
public class WebhookInfo
{
    /// <summary>
    /// Webhook URL, may be empty if webhook is not set up
    /// </summary>
    [JsonPropertyName("url")]
    [JsonRequired]
    public string Url { get; set; } = null!;

    /// <summary>
    /// True , if a custom certificate was provided for webhook certificate checks
    /// </summary>
    [JsonPropertyName("has_custom_certificate")]
    [JsonRequired]
    public bool HasCustomCertificate { get; set; }

    /// <summary>
    /// Number of updates awaiting delivery
    /// </summary>
    [JsonPropertyName("pending_update_count")]
    [JsonRequired]
    public int PendingUpdateCount { get; set; }

    /// <summary>
    /// Optional. Currently used webhook IP address
    /// </summary>
    [JsonPropertyName("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>
    /// Optional. Unix time for the most recent error that happened when trying to deliver an update via webhook
    /// </summary>
    [JsonPropertyName("last_error_date")]
    public int? LastErrorDate { get; set; }

    /// <summary>
    /// Optional. Error message in human-readable format for the most recent error that happened when trying to
    /// deliver an update via webhook
    /// </summary>
    [JsonPropertyName("last_error_message")]
    public string? LastErrorMessage { get; set; }

    /// <summary>
    /// Optional. Unix time of the most recent error that happened when trying to synchronize available updates
    /// with Telegram datacenters
    /// </summary>
    [JsonPropertyName("last_synchronization_error_date")]
    public int? LastSynchronizationErrorDate { get; set; }

    /// <summary>
    /// Optional. The maximum allowed number of simultaneous HTTPS connections to the webhook for update delivery
    /// </summary>
    [JsonPropertyName("max_connections")]
    public int? MaxConnections { get; set; }

    /// <summary>
    /// Optional. A list of update types the bot is subscribed to. Defaults to all update types except
    /// chat_member , message_reaction , and message_reaction_count .
    /// </summary>
    [JsonPropertyName("allowed_updates")]
    public IEnumerable<string>? AllowedUpdates { get; set; }
}
