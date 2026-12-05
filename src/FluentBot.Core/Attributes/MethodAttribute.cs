namespace FluentBot.Core.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class MethodAttribute(string method) : Attribute
{
    public string Method { get; } = method;
}
