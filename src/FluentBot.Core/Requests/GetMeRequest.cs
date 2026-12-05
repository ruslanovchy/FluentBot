namespace FluentBot.Core.Requests;

public class GetMeRequest : RequestBase
{
    public override string MethodName => "getMe";

    public override HttpMethod Method => HttpMethod.Get;
}
