using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes that no specific value for the menu button was set.
/// </summary>
public class MenuButtonDefault : MenuButton
{
    /// <summary>
    /// Type of the button, must be default
    /// </summary>
    [JsonIgnore]
    public override MenuButtonType Type => MenuButtonType.Default;
}
