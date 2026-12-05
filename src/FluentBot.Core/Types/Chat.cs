namespace FluentBot.Core.Types;

public class Chat
{
    public int Id { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsForum { get; set; }

    public bool IsDirectMessages { get; set; }
}
