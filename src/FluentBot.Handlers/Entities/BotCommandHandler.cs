using FluentBot.Core;
using FluentBot.Core.Types;
using FluentBot.Handlers.FluentMarkup;

namespace FluentBot.Handlers.Entities;

public partial class BotCommandHandler 
{
    public BotCommandHandler()
    {

    }

    public Update Update { get; set; } = null!;

    public Message? Message { get; set; }

    public CallbackQuery? CallbackQuery { get; set; }

    public ITelegramBotClient Client { get; set; } = null!;

    public static InlineKeyboardMarkupBuilder InlineMarkup()
    {
        return new InlineKeyboardMarkupBuilder();
    }
}
