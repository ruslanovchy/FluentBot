using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an incoming query from a forwarded message with a shared widget created by the
/// bot. Use answerWidgetQuery to answer the query. Each user can send at most 5 queries per 5 seconds to the
/// bot from all its widgets.
/// </summary>
public class SharedWidgetQuery
{
    /// <summary>
    /// Unique identifier for this query
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; set; } = null!;

    /// <summary>
    /// Sender
    /// </summary>
    [JsonPropertyName("from")]
    [JsonRequired]
    public User From { get; set; } = null!;

    /// <summary>
    /// Type of the query
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public WidgetQueryType Type { get; set; } = null!;

    /// <summary>
    /// Data of the query, 1-64 bytes
    /// </summary>
    [JsonPropertyName("data")]
    [JsonRequired]
    public string Data { get; set; } = null!;

    /// <summary>
    /// Unique identifier of the shared widget, which sent the query
    /// </summary>
    [JsonPropertyName("widget_id")]
    [JsonRequired]
    public string WidgetId { get; set; } = null!;
}
