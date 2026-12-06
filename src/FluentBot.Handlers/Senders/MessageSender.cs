using FluentBot.Core;
using FluentBot.Core.Methods;
using FluentBot.Core.Types;
using System.Runtime.CompilerServices;

namespace FluentBot.Handlers.Senders;

public class MessageSender
{
    private readonly ITelegramBotClient client;

    private string? text;
    private long chatId = default;
    private string? businessConnectionId = default;
    private long messageThreadId = default;
    private long directMessagesTopicId = default;
    private EphemeralMessageParameters? ephemeralMessageParameters = default;
    private string? parseMode = default;
    private IEnumerable<MessageEntity>? entities = default;
    private LinkPreviewOptions? linkPreviewOptions = default;
    private bool disableNotification = default;
    private bool protectContent = default;
    private string? allowPaidBroadcast = default;
    private string? messageEffectId = default;
    private SuggestedPostParameters? suggestedPostParameters = default;
    private ReplyParameters? replyParameters = default;
    private ReplyKeyboardMarkup? replyMarkup = default;

    public MessageSender(ITelegramBotClient client)
    {
        this.client = client;
    }

    public MessageSender Text(string text)
    {
        this.text = text;
        return this;
    }

    public MessageSender ChatId(long chatId)
    {
        this.chatId = chatId;
        return this;
    }

    public MessageSender BusinessConnectionId(string businessConnectionId)
    {
        this.businessConnectionId = businessConnectionId;
        return this;
    }

    public MessageSender MessageThreadId(long messageThreadId)
    {
        this.messageThreadId = messageThreadId;
        return this;
    }

    public MessageSender DirectMessagesTopicId(long directMessagesTopicId)
    {
        this.directMessagesTopicId = directMessagesTopicId;
        return this;
    }

    public MessageSender EphemeralMessageParameters(EphemeralMessageParameters ephemeralMessageParameters)
    {
        this.ephemeralMessageParameters = ephemeralMessageParameters;
        return this;
    }

    public MessageSender ParseMode(string parseMode)
    {
        this.parseMode = parseMode;
        return this;
    }

    public MessageSender Entities(IEnumerable<MessageEntity> entities)
    {
        this.entities = entities;
        return this;
    }

    public MessageSender LinkPreviewOptions(LinkPreviewOptions linkPreviewOptions)
    {
        this.linkPreviewOptions = linkPreviewOptions;
        return this;
    }

    public MessageSender DisableNotification(bool disableNotification)
    {
        this.disableNotification = disableNotification;
        return this;
    }

    public MessageSender ProtectContent(bool protectContent)
    {
        this.protectContent = protectContent;
        return this;
    }

    public MessageSender AllowPaidBroadcast(string allowPaidBroadcast)
    {
        this.allowPaidBroadcast = allowPaidBroadcast;
        return this;
    }

    public MessageSender MessageEffectId(string messageEffectId)
    {
        this.messageEffectId = messageEffectId;
        return this;
    }

    public MessageSender SuggestedPostParameters(SuggestedPostParameters suggestedPostParameters)
    {
        this.suggestedPostParameters = suggestedPostParameters;
        return this;
    }

    public MessageSender ReplyParameters(ReplyParameters replyParameters)
    {
        this.replyParameters = replyParameters;
        return this;
    }

    public MessageSender ReplyMarkup(ReplyKeyboardMarkup replyMarkup)
    {
        this.replyMarkup = replyMarkup;
        return this;
    }

    public async Task Send()
    {
        await client.SendMessage(
            text ?? string.Empty,
            chatId,
            businessConnectionId,
            messageThreadId,
            directMessagesTopicId,
            ephemeralMessageParameters,
            parseMode,
            entities,
            linkPreviewOptions,
            disableNotification,
            protectContent,
            allowPaidBroadcast,
            messageEffectId,
            suggestedPostParameters,
            replyParameters,
            replyMarkup);
    }

    public TaskAwaiter GetAwaiter()
    {
        return Send().GetAwaiter();
    }
}