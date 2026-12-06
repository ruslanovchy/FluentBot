using FluentBot.Core.Types;

namespace FluentBot.Handlers.Markup;

public class InlineKeyboardMarkupBuilder
{
    private readonly List<List<InlineKeyboardButton>> _rows = [];

    public InlineKeyboardMarkupBuilder Row(Action<InlineKeyboardRowBuilder> configureRow)
    {
        var rowButtons = new List<InlineKeyboardButton>();
        configureRow(new InlineKeyboardRowBuilder(rowButtons));
        _rows.Add(rowButtons);
        return this;
    }

    public InlineKeyboardMarkup Build() => new(_rows);

    public static implicit operator InlineKeyboardMarkup(InlineKeyboardMarkupBuilder builder) => builder.Build();
}

public class InlineKeyboardRowBuilder
{
    private readonly List<InlineKeyboardButton> _buttons;

    internal InlineKeyboardRowBuilder(List<InlineKeyboardButton> buttons)
    {
        _buttons = buttons;
    }

    public InlineKeyboardRowBuilder Button(string text, string callbackData)
    {
        _buttons.Add(new InlineKeyboardButton { Text = text, CallbackData = callbackData });
        return this;
    }

    public InlineKeyboardRowBuilder Button(string text, Action<InlineKeyboardButtonBuilder> configureButton)
    {
        var button = new InlineKeyboardButton { Text = text };
        configureButton(new InlineKeyboardButtonBuilder(button));
        _buttons.Add(button);
        return this;
    }
}

public class InlineKeyboardButtonBuilder
{
    internal InlineKeyboardButton Model { get; }

    internal InlineKeyboardButtonBuilder(InlineKeyboardButton model)
    {
        Model = model;
    }
}