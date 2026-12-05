using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes the bot's menu button in a private chat. Currently, it can be one of
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(MenuButtonCommands), "commands")]
[JsonDerivedType(typeof(MenuButtonWebApp), "web_app")]
[JsonDerivedType(typeof(MenuButtonDefault), "default")]
public abstract class MenuButton
{
    /// <summary>
    /// Type of the button
    /// </summary>
    [JsonPropertyName("type")]
    public abstract MenuButtonType Type { get; }
}
