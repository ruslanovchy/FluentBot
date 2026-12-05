namespace FluentBot.Core.Types;

/// <summary>
/// This object represents a Telegram user or bot.
/// </summary>
public class User
{
    /// <summary>
    /// Unique identifier for this user or bot. 
    /// This number may have more than 32 significant bits and some programming 
    /// languages may have difficulty/silent defects in interpreting it. 
    /// But it has at most 52 significant bits, 
    /// so a 64-bit integer or double-precision float type is safe for storing this identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// True, if this user is a bot
    /// </summary>
    public bool IsBot { get; set; }

    /// <summary>
    /// User's or bot's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Optional. User's or bot's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Optional. User's or bot's username
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Optional. IETF language tag of the user's language
    /// </summary>
    public string LanguageCode { get; set; } = string.Empty;

    /// <summary>
    /// Optional. True, if this user is a Telegram Premium user
    /// </summary>
    public bool IsPremium { get; set; }

    /// <summary>
    /// Optional. True, if this user added the bot to the attachment menu
    /// </summary>
    public bool AddedToAttachmentMenu { get; set; }
}
