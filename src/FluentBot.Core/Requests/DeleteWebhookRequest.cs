using System.Text.Json.Serialization;

namespace FluentBot.Core.Requests;

/// <summary>
/// Use this method to remove webhook integration if you decide to switch back to getUpdates. Returns True on success.
/// </summary>
public class DeleteWebhookRequest : RequestBase
{
    public override HttpMethod Method => HttpMethod.Post;

    public override string MethodName => "deleteWebhook";

    /// <summary>
    /// Pass True to drop all pending updates
    /// </summary>
    [JsonPropertyName("drop_pending_updates")]
    public bool? DropPendingUpdates { get; set; } = null;
}
