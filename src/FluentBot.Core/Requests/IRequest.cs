using System.Text.Json;

namespace FluentBot.Core.Requests;

public interface IRequest
{
    /// <summary>
    /// Method type. GET, POST, PUT, PATCH, DELETE
    /// </summary>
    HttpMethod Method { get; }

    /// <summary>
    /// The name of method.
    /// </summary>
    string MethodName { get; }

    /// <summary>
    /// Creates Http content for request.
    /// </summary>
    /// <returns>Http content.</returns>
    HttpContent ToHttpContent(JsonSerializerOptions? jsonOptions = null);
}