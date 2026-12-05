namespace FluentBot.Handlers.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class BotCommandAttribute(string route) : Attribute
{
    public string Command { get; set; } = route;
}
