using FluentBot.Core.Types;

namespace FluentBot.Handlers.Markup;

public class ReplyKeyboardMarkupBuilder
{
    private readonly List<List<KeyboardButton>> _rows = [];

    public ReplyKeyboardMarkupBuilder Row(Action<KeyboardButtonRowBuilder> configureRow)
    {
        var rowButtons = new List<KeyboardButton>();
        configureRow(new KeyboardButtonRowBuilder(rowButtons));
        _rows.Add(rowButtons);
        return this;
    }

    public ReplyKeyboardMarkup Build() => new() { Keyboard = _rows };

    public static implicit operator ReplyKeyboardMarkup(ReplyKeyboardMarkupBuilder builder) => builder.Build();
}

public class KeyboardButtonRowBuilder
{
    private readonly List<KeyboardButton> _buttons;

    internal KeyboardButtonRowBuilder(List<KeyboardButton> buttons)
    {
        _buttons = buttons;
    }

    public KeyboardButtonRowBuilder Button(string text)
    {
        _buttons.Add(new KeyboardButton { Text = text });
        return this;
    }

    public KeyboardButtonRowBuilder Button(string text, Action<ReplyKeyboardButtonBuilder> configureButton)
    {
        var button = new KeyboardButton { Text = text };
        configureButton(new ReplyKeyboardButtonBuilder(button));
        _buttons.Add(button);
        return this;
    }
}

public class ReplyKeyboardButtonBuilder
{
    internal KeyboardButton Model { get; }

    internal ReplyKeyboardButtonBuilder(KeyboardButton model)
    {
        Model = model;
    }
}