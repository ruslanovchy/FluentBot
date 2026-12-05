namespace FluentBot.Core.Requests;

public abstract class RequestBase : IRequest
{
    public abstract HttpMethod Method { get; }

    public abstract string MethodName { get; }

    public HttpContent ToHttpContent()
    {
        return JsonContent.Create(this);
    }
}
