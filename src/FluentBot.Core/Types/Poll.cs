using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about a poll.
/// </summary>
public class Poll
{
    /// <summary>
    /// Unique poll identifier
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; set; } = null!;

    /// <summary>
    /// Poll question, 1-300 characters
    /// </summary>
    [JsonPropertyName("question")]
    [JsonRequired]
    public string Question { get; set; } = null!;

    /// <summary>
    /// Optional. Special entities that appear in the question . Currently, only custom emoji entities are
    /// allowed in poll questions
    /// </summary>
    [JsonPropertyName("question_entities")]
    public IEnumerable<MessageEntity>? QuestionEntities { get; set; }

    /// <summary>
    /// List of poll options
    /// </summary>
    [JsonPropertyName("options")]
    [JsonRequired]
    public IEnumerable<PollOption> Options { get; set; } = [];

    /// <summary>
    /// Total number of users that voted in the poll
    /// </summary>
    [JsonPropertyName("total_voter_count")]
    [JsonRequired]
    public int TotalVoterCount { get; set; }

    /// <summary>
    /// True , if the poll is closed
    /// </summary>
    [JsonPropertyName("is_closed")]
    [JsonRequired]
    public bool IsClosed { get; set; }

    /// <summary>
    /// True , if the poll is anonymous
    /// </summary>
    [JsonPropertyName("is_anonymous")]
    [JsonRequired]
    public bool IsAnonymous { get; set; }

    /// <summary>
    /// Poll type, currently can be “regular” or “quiz”
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = null!;

    /// <summary>
    /// True , if the poll allows multiple answers
    /// </summary>
    [JsonPropertyName("allows_multiple_answers")]
    [JsonRequired]
    public bool AllowsMultipleAnswers { get; set; }

    /// <summary>
    /// True , if the poll allows changing the chosen answer options
    /// </summary>
    [JsonPropertyName("allows_revoting")]
    [JsonRequired]
    public bool AllowsRevoting { get; set; }

    /// <summary>
    /// True , if voting is limited to users who have been members of the chat where the poll was originally sent
    /// for more than 24 hours
    /// </summary>
    [JsonPropertyName("members_only")]
    [JsonRequired]
    public bool MembersOnly { get; set; }

    /// <summary>
    /// Optional. A list of two-letter ISO 3166-1 alpha-2 country codes indicating the countries from which users
    /// can vote in the poll. The country code “FT” is used for users with anonymous numbers. If omitted, then
    /// users from any country can participate in the poll.
    /// </summary>
    [JsonPropertyName("country_codes")]
    public IEnumerable<string>? CountryCodes { get; set; }

    /// <summary>
    /// Optional. Array of 0-based identifiers of the correct answer options. Available only for polls in quiz
    /// mode which are closed or were sent (not forwarded) by the bot or to the private chat with the bot.
    /// </summary>
    [JsonPropertyName("correct_option_ids")]
    public IEnumerable<int>? CorrectOptionIds { get; set; }

    /// <summary>
    /// Optional. Text that is shown when a user chooses an incorrect answer or taps on the lamp icon in a
    /// quiz-style poll, 0-200 characters
    /// </summary>
    [JsonPropertyName("explanation")]
    public string? Explanation { get; set; }

    /// <summary>
    /// Optional. Special entities like usernames, URLs, bot commands, etc. that appear in the explanation
    /// </summary>
    [JsonPropertyName("explanation_entities")]
    public IEnumerable<MessageEntity>? ExplanationEntities { get; set; }

    /// <summary>
    /// Optional. Media added to the quiz explanation
    /// </summary>
    [JsonPropertyName("explanation_media")]
    public PollMedia? ExplanationMedia { get; set; }

    /// <summary>
    /// Optional. Amount of time in seconds the poll will be active after creation
    /// </summary>
    [JsonPropertyName("open_period")]
    public int? OpenPeriod { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the poll will be automatically closed
    /// </summary>
    [JsonPropertyName("close_date")]
    public int? CloseDate { get; set; }

    /// <summary>
    /// Optional. Description of the poll; for polls inside the Message object only
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Optional. Special entities like usernames, URLs, bot commands, etc. that appear in the description
    /// </summary>
    [JsonPropertyName("description_entities")]
    public IEnumerable<MessageEntity>? DescriptionEntities { get; set; }

    /// <summary>
    /// Optional. Media added to the poll description; for polls inside the Message object only
    /// </summary>
    [JsonPropertyName("media")]
    public PollMedia? Media { get; set; }
}
