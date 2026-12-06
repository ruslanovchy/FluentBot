using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Upon receiving a message with this object, Telegram clients will display a reply interface to the user
/// (act as if the user has selected the bot's message and tapped 'Reply'). This can be extremely useful if
/// you want to create user-friendly step-by-step interfaces without having to sacrifice privacy mode . Not
/// supported in channels and for messages sent on behalf of a business account.
/// </summary>
public class ForceReplyMarkup : ReplyKeyboardMarkup
{
    public override bool? ForceReply { get => true; set { } }
}
