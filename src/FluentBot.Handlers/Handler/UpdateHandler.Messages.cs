using FluentBot.Core.Types;
using FluentBot.Handlers.Senders;
using System.Diagnostics.CodeAnalysis;

namespace FluentBot.Handlers.Handler;

public partial class UpdateHandler
{
    [MemberNotNullWhen(true, nameof(Message))]
    public bool IsMessage => Message != null;

    [MemberNotNullWhen(true, nameof(CallbackQuery))]
    public bool IsCallback => CallbackQuery != null;

    [MemberNotNullWhen(true, nameof(CallbackQuery), nameof(CallbackMessage))]
    public bool HasCallbackMessage => CallbackMessage != null;
    public Message? CallbackMessage => CallbackQuery?.Message as Message;

    public bool IsCallbackMessageInaccessable => CallbackQuery?.Message is InaccessibleMessage;

    public bool TryGetCallbackMessage([NotNullWhen(true)] out Message? message)
    {
        message = CallbackMessage;
        return message != null;
    }

    public MessageSender MessageAnswer(string? text = null)
    {
        var sender = new MessageSender(Client);
        var prevMessage = IsCallback ? CallbackMessage : Message;

        if (text != null)
        {
            sender.Text(text);
        }
        if (prevMessage != null)
        {
            sender.ChatId(prevMessage.Chat.Id);
        }

        return sender;
    }
}
