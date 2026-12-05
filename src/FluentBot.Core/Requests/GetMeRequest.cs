namespace FluentBot.Core.Requests;

public class GetMeRequest : RequestBase
{
    public override string MethodUrl => "getMe";

    public override HttpMethod Method => HttpMethod.Get;


}
