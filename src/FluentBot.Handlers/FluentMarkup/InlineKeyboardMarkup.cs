using FluentBot.Core.Types;

namespace FluentBot.Handlers.FluentMarkup;

public class InlineKeyboardMarkupBuilder
{
    private List<List<InlineKeyboardButton>> rows;

    private List<InlineKeyboardButton> currentRow;

    public InlineKeyboardMarkupBuilder()
    {
        this.currentRow = [];
        this.rows = [currentRow];
    }

    public InlineKeyboardMarkup Build()
    {
        return new InlineKeyboardMarkup(rows);
    }

    public InlineKeyboardMarkupBuilder WithRow()
    {
        if (currentRow.Count == 0)
        {
            return this;
        }
        List<InlineKeyboardButton> newRow = [];
        rows.Add(newRow);
        currentRow = newRow;

        return this;
    }

    public InlineKeyboardMarkupBuilder WithButton(string text, string callbackData)
    {
        if (currentRow == null)
        {
            throw new Exception("Current row is null!");
        }

        var newButton = new InlineKeyboardButton(text, callbackData);
        currentRow.Add(newButton);
        return this;
    }
}
