namespace FluentBot.Core.Requests;

public interface IRequest
{
    HttpMethod Method { get; }
    string MethodUrl { get; }
}