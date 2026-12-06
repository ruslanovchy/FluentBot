using FluentBot.Core.Types;

namespace FluentBot.Core.Requests;

/// <summary>
/// A simple method for testing your bot's authentication token. 
/// Requires no parameters. 
/// Returns information about the bot in the form of a <see cref="BotFullInfo"/> object.
/// </summary>
public class GetMeRequest : RequestBase
{
    public override string MethodName => "getMe";

    public override HttpMethod Method => HttpMethod.Get;
}
