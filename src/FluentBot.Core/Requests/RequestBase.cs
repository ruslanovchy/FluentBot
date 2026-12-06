using FluentBot.Core.Configuration;
using System.Text.Json;

namespace FluentBot.Core.Requests;

public abstract class RequestBase : IRequest
{
    public abstract HttpMethod Method { get; }

    public abstract string MethodName { get; }

    public HttpContent ToHttpContent(JsonSerializerOptions? jsonOptions = null)
    {
        return JsonContent.Create(this, GetType(), options: jsonOptions);
    }
}

public static class RequestContentType
{
    public const string Json = "application/json";
    public const string Form = "multipart/form-data";
}
