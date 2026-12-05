using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents an answer of a user in a non-anonymous poll.
/// </summary>
public class PollAnswer
{
    /// <summary>
    /// Unique poll identifier
    /// </summary>
    [JsonPropertyName("poll_id")]
    [JsonRequired]
    public string PollId { get; set; } = null!;

    /// <summary>
    /// Optional. The chat that changed the answer to the poll, if the voter is anonymous
    /// </summary>
    [JsonPropertyName("voter_chat")]
    public Chat? VoterChat { get; set; }

    /// <summary>
    /// Optional. The user that changed the answer to the poll, if the voter isn't anonymous
    /// </summary>
    [JsonPropertyName("user")]
    public User? User { get; set; }

    /// <summary>
    /// 0-based identifiers of chosen answer options. May be empty if the vote was retracted.
    /// </summary>
    [JsonPropertyName("option_ids")]
    [JsonRequired]
    public IEnumerable<int> OptionIds { get; set; } = [];

    /// <summary>
    /// Persistent identifiers of the chosen answer options. May be empty if the vote was retracted.
    /// </summary>
    [JsonPropertyName("option_persistent_ids")]
    [JsonRequired]
    public IEnumerable<string> OptionPersistentIds { get; set; } = [];
}
