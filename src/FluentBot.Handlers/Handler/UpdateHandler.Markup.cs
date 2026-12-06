using FluentBot.Handlers.Markup;
using FluentBot.Core.Types;

namespace FluentBot.Handlers.Handler;

public partial class UpdateHandler
{
    public static InlineKeyboardMarkupBuilder InlineMarkup()
    {
        return new InlineKeyboardMarkupBuilder();
    }

    public static ReplyKeyboardMarkupBuilder ReplyMarkup()
    {
        return new ReplyKeyboardMarkupBuilder();
    }

    public static ReplyKeyboardRemove RemoveReply()
    {
        return new ReplyKeyboardRemove();
    }

    public static ForceReplyMarkup ForceReply()
    {
        return new ForceReplyMarkup();
    }
}
