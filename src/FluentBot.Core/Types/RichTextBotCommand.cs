using FluentBot.Core.Enums;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// A bot command.
/// </summary>
public class RichTextBotCommand : RichText
{
    /// <summary>
    /// Type of the rich text, always “bot_command”
    /// </summary>
    [JsonIgnore]
    public override RichTextType Type => RichTextType.BotCommand;

    /// <summary>
    /// The text
    /// </summary>
    [JsonPropertyName("text")]
    [JsonRequired]
    public RichText Text { get; set; } = null!;

    /// <summary>
    /// The bot command
    /// </summary>
    [JsonPropertyName("bot_command")]
    [JsonRequired]
    public string BotCommand { get; set; } = null!;
}
