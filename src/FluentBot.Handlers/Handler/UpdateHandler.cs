using FluentBot.Core;
using FluentBot.Core.Types;

namespace FluentBot.Handlers.Handler;

public partial class UpdateHandler 
{
    public Update Update { get; set; } = null!;

    public Message? Message { get; set; }

    public CallbackQuery? CallbackQuery { get; set; }

    public ITelegramBotClient Client { get; set; } = null!;
}
