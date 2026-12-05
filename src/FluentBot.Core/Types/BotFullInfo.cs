using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains full information about the bot itself.
/// </summary>
public class BotFullInfo
{
    /// <summary>
    /// Unique identifier for this bot. This number may have more than 32 significant bits and some programming
    /// languages may have difficulty/silent defects in interpreting it. But it has at most 52 significant bits,
    /// so a 64-bit integer or double-precision float type is safe for storing this identifier.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public long Id { get; set; }

    /// <summary>
    /// Always True
    /// </summary>
    [JsonPropertyName("is_bot")]
    [JsonRequired]
    public bool IsBot { get; set; }

    /// <summary>
    /// Bot's first name
    /// </summary>
    [JsonPropertyName("first_name")]
    [JsonRequired]
    public string FirstName { get; set; } = null!;

    /// <summary>
    /// Optional. Bot's username
    /// </summary>
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    /// <summary>
    /// Optional. If non-empty, the list of all active usernames of the bot
    /// </summary>
    [JsonPropertyName("active_usernames")]
    public IEnumerable<string>? ActiveUsernames { get; set; }

    /// <summary>
    /// True , if the bot can be added to groups
    /// </summary>
    [JsonPropertyName("can_join_groups")]
    [JsonRequired]
    public bool CanJoinGroups { get; set; }

    /// <summary>
    /// True , if privacy mode is disabled for the bot
    /// </summary>
    [JsonPropertyName("can_read_all_group_messages")]
    [JsonRequired]
    public bool CanReadAllGroupMessages { get; set; }

    /// <summary>
    /// True , if the bot supports guest queries from chats it is not a member of
    /// </summary>
    [JsonPropertyName("supports_guest_queries")]
    [JsonRequired]
    public bool SupportsGuestQueries { get; set; }

    /// <summary>
    /// True , if the bot supports inline queries
    /// </summary>
    [JsonPropertyName("supports_inline_queries")]
    [JsonRequired]
    public bool SupportsInlineQueries { get; set; }

    /// <summary>
    /// Optional. Placeholder for inline queries, which is shown in the input field after the bot's username;
    /// omitted if the default placeholder is used
    /// </summary>
    [JsonPropertyName("inline_query_placeholder")]
    public string? InlineQueryPlaceholder { get; set; }

    /// <summary>
    /// True , if the bot requests the location of the user with every inline query
    /// </summary>
    [JsonPropertyName("needs_inline_query_location")]
    [JsonRequired]
    public bool NeedsInlineQueryLocation { get; set; }

    /// <summary>
    /// True , if the bot can be connected to a user account to manage it
    /// </summary>
    [JsonPropertyName("can_connect_to_business")]
    [JsonRequired]
    public bool CanConnectToBusiness { get; set; }

    /// <summary>
    /// True , if the bot has a main Web App
    /// </summary>
    [JsonPropertyName("has_main_web_app")]
    [JsonRequired]
    public bool HasMainWebApp { get; set; }

    /// <summary>
    /// True , if the bot has forum topic mode enabled in private chats
    /// </summary>
    [JsonPropertyName("has_topics_enabled")]
    [JsonRequired]
    public bool HasTopicsEnabled { get; set; }

    /// <summary>
    /// True , if the bot allows users to create and delete topics in private chats
    /// </summary>
    [JsonPropertyName("allows_users_to_create_topics")]
    [JsonRequired]
    public bool AllowsUsersToCreateTopics { get; set; }

    /// <summary>
    /// True , if topics in private chats with the bot are shown in a sidebar
    /// </summary>
    [JsonPropertyName("has_topic_sidebar")]
    [JsonRequired]
    public bool HasTopicSidebar { get; set; }

    /// <summary>
    /// True , if other bots can be created to be controlled by the bot
    /// </summary>
    [JsonPropertyName("can_manage_bots")]
    [JsonRequired]
    public bool CanManageBots { get; set; }

    /// <summary>
    /// True , if the bot supports join request queries and can be assigned to process them
    /// </summary>
    [JsonPropertyName("supports_join_request_queries")]
    [JsonRequired]
    public bool SupportsJoinRequestQueries { get; set; }
}
