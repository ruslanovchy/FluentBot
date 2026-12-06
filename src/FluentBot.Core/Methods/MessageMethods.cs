using FluentBot.Core.Requests;
using FluentBot.Core.Types;

namespace FluentBot.Core.Methods;

public static class MessageMethods
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="text">	Text of the message to be sent, 1-4096 characters after entities parsing</param>
    /// <param name="chatId">Unique identifier for the target chat or username of the target bot, supergroup, or channel in the format @username; required unless the message is sent as an ephemeral reply to a callback query</param>
    /// <param name="businessConnectionId">Unique identifier of the business connection on behalf of which the message will be sent</param>
    /// <param name="messageThreadId">Unique identifier for the target message thread (topic) of a forum; for forum supergroups and private chats of bots with forum topic mode enabled only</param>
    /// <param name="directMessagesTopicId">Identifier of the direct messages topic to which the message will be sent; required if the message is sent to a direct messages chat</param>
    /// <param name="ephemeralMessageParameters">A JSON-serialized object containing the parameters of the ephemeral message to send</param>
    /// <param name="parseMode">Mode for parsing entities in the message text. See formatting options for more details.</param>
    /// <param name="entities">A JSON-serialized list of special entities that appear in message text, which can be specified instead of parse_mode</param>
    /// <param name="linkPreviewOptions">Link preview generation options for the message</param>
    /// <param name="disableNotification">Sends the message silently. Users will receive a notification with no sound.</param>
    /// <param name="protectContent">Protects the contents of the sent message from forwarding and saving</param>
    /// <param name="allowPaidBroadcast">Pass True to allow up to 1000 messages per second, ignoring broadcasting limits for a fee of 0.1 Telegram Stars per message. The relevant Stars will be withdrawn from the bot's balance.</param>
    /// <param name="messageEffectId">Unique identifier of the message effect to be added to the message; for private chats only</param>
    /// <param name="suggestedPostParameters">A JSON-serialized object containing the parameters of the suggested post to send; for direct messages chats only. If the message is sent as a reply to another suggested post, then that suggested post is automatically declined.</param>
    /// <param name="replyParameters">Description of the message to reply to</param>
    /// <param name="replyMarkup">Additional interface options. A JSON-serialized object for an inline keyboard, custom reply keyboard, instructions to remove a reply keyboard or to force a reply from the user.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    public static async Task SendMessage(
        this ITelegramBotClient client,
        string text,
        long chatId = default,
        string? businessConnectionId = default,
        long messageThreadId = default,
        long directMessagesTopicId = default,
        EphemeralMessageParameters? ephemeralMessageParameters = default,
        string? parseMode = default,
        IEnumerable<MessageEntity>? entities = default,
        LinkPreviewOptions? linkPreviewOptions = default,
        bool disableNotification = default,
        bool protectContent = default,
        string? allowPaidBroadcast = default,
        string? messageEffectId = default,
        SuggestedPostParameters? suggestedPostParameters = default,
        ReplyParameters? replyParameters = default,
        ReplyKeyboardMarkup? replyMarkup = default,
        CancellationToken cancellationToken = default)
    {
        var request = new SendMessageRequest
        {
            Text = text,
            ChatId = chatId,
            BusinessConnectionId = businessConnectionId,
            MessageThreadId = messageThreadId,
            DirectMessagesTopicId = directMessagesTopicId,
            EphemeralMessageParameters = ephemeralMessageParameters,
            ParseMode = parseMode,
            Entities = entities,
            LinkPreviewOptions = linkPreviewOptions,
            DisableNotification = disableNotification,
            ProtectContent = protectContent,
            AllowPaidBroadcast = allowPaidBroadcast,
            MessageEffectId = messageEffectId,
            SuggestedPostParameters = suggestedPostParameters,
            ReplyParameters = replyParameters,
            ReplyMarkup = replyMarkup,
        };

        var response = await client.SendRequest(request, cancellationToken);
    }
}
