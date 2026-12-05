using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class ReactionType
{
    /// <summary>
    /// Type of the reaction. Either "emoji" or "custom_emoji" or "paid".
    /// </summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Reaction emoji. Currently, it can be one of 
    /// "❤", "👍", "👎", "🔥", "🥰", "👏", "😁", "🤔", "🤯", 
    /// "😱", "🤬", "😢", "🎉", "🤩", "🤮", "💩", "🙏", "👌", 
    /// "🕊", "🤡", "🥱", "🥴", "😍", "🐳", "❤‍🔥", "🌚", "🌭", 
    /// "💯", "🤣", "⚡", "🍌", "🏆", "💔", "🤨", "😐", "🍓", 
    /// "🍾", "💋", "🖕", "😈", "😴", "😭", "🤓", "👻", "👨‍💻", 
    /// "👀", "🎃", "🙈", "😇", "😨", "🤝", "✍", "🤗", "🫡", 
    /// "🎅", "🎄", "☃", "💅", "🤪", "🗿", "🆒", "💘", "🙉", 
    /// "🦄", "😘", "💊", "🙊", "😎", "👾", "🤷‍♂", "🤷", "🤷‍♀", "😡".
    /// </summary>
    [JsonPropertyName("emoji")]
    public string Emoji { get; set; } = string.Empty;

    /// <summary>
    /// Custom emoji identifier
    /// </summary>
    [JsonPropertyName("custom_emoji_id")]
    public string CustomerEmojiId { get; set; } = string.Empty;
}
