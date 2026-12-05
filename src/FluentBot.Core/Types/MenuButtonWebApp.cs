using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Represents a menu button, which launches a Web App .
/// </summary>
public class MenuButtonWebApp : MenuButton
{
    /// <summary>
    /// Type of the button, must be web_app
    /// </summary>
    [JsonIgnore]
    public override MenuButtonType Type => MenuButtonType.WebApp;

    /// <summary>
    /// Text on the button
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public string Text { get; set; } = null!;

    /// <summary>
    /// Description of the Web App that will be launched when the user presses the button. The Web App will be
    /// able to send an arbitrary message on behalf of the user using the method answerWebAppQuery .
    /// Alternatively, a t.me link to a Web App of the bot can be specified in the object instead of the Web
    /// App's URL, in which case the Web App will be opened as if the user pressed the link.
    /// </summary>
    [JsonPropertyName("web_app")]
    [JsonRequired]
    public WebAppInfo WebApp { get; set; } = null!;
}
