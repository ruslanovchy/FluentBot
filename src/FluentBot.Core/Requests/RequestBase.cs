namespace FluentBot.Core.Requests;

public abstract class RequestBase : IRequest
{
    public abstract HttpMethod Method { get; }

    public abstract string MethodUrl { get; }
}
