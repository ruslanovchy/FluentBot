using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object represents one button of an inline keyboard. Exactly one of the fields other than text ,
/// icon_custom_emoji_id , and style must be used to specify the type of the button.
/// </summary>
public class InlineKeyboardButton : KeyboardButton
{
    public InlineKeyboardButton()
    {
    }

    public InlineKeyboardButton(string text, string callbackData)
    {
        Text = text;
        CallbackData = callbackData;
    }

    /// <summary>
    /// Optional. HTTP or tg:// URL to be opened when the button is pressed. Links tg://user?id=&lt;user_id&gt;
    /// can be used to mention a user by their identifier without using a username, if this is allowed by their
    /// privacy settings.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Optional. Data to be sent in a callback query to the bot when the button is pressed, 1-64 bytes
    /// </summary>
    [JsonPropertyName("callback_data")]
    public string? CallbackData { get; set; }

    /// <summary>
    /// Optional. An HTTPS URL used to automatically authorize the user. Can be used as a replacement for the
    /// Telegram Login Widget . Not supported for ephemeral messages.
    /// </summary>
    [JsonPropertyName("login_url")]
    public LoginUrl? LoginUrl { get; set; }

    /// <summary>
    /// Optional. If set, pressing the button will prompt the user to select one of their chats, open that chat
    /// and insert the bot's username and the specified inline query in the input field. May be empty, in which
    /// case just the bot's username will be inserted. Not supported for messages sent in channel direct messages
    /// chats and on behalf of a business account.
    /// </summary>
    [JsonPropertyName("switch_inline_query")]
    public string? SwitchInlineQuery { get; set; }

    /// <summary>
    /// Optional. If set, pressing the button will insert the bot's username and the specified inline query in
    /// the current chat's input field. May be empty, in which case only the bot's username will be inserted.
    /// This offers a quick way for the user to open your bot in inline mode in the same chat - good for
    /// selecting something from multiple options. Not supported in channels and for messages sent in channel
    /// direct messages chats and on behalf of a business account.
    /// </summary>
    [JsonPropertyName("switch_inline_query_current_chat")]
    public string? SwitchInlineQueryCurrentChat { get; set; }

    /// <summary>
    /// Optional. If set, pressing the button will prompt the user to select one of their chats of the specified
    /// type, open that chat and insert the bot's username and the specified inline query in the input field. Not
    /// supported for messages sent in channel direct messages chats and on behalf of a business account.
    /// </summary>
    [JsonPropertyName("switch_inline_query_chosen_chat")]
    public SwitchInlineQueryChosenChat? SwitchInlineQueryChosenChat { get; set; }

    /// <summary>
    /// Optional. Description of the button that copies the specified text to the clipboard
    /// </summary>
    [JsonPropertyName("copy_text")]
    public CopyTextButton? CopyText { get; set; }

    /// <summary>
    /// Optional. Description of the game that will be launched when the user presses the button. NOTE: This type
    /// of button must always be the first button in the first row.
    /// </summary>
    [JsonPropertyName("callback_game")]
    public CallbackGame? CallbackGame { get; set; }

    /// <summary>
    /// Optional. Specify True to send a Pay button . Substrings “ ” and “XTR” in the button's text will be
    /// replaced with a Telegram Star icon. NOTE: This type of button must always be the first button in the
    /// first row and can only be used in invoice messages.
    /// </summary>
    [JsonPropertyName("pay")]
    public bool? Pay { get; set; }

    /// <summary>
    /// Optional. If set, then the button is disabled and does nothing
    /// </summary>
    [JsonPropertyName("disabled")]
    public DisabledButton? Disabled { get; set; }
}
