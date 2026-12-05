namespace FluentBot.Core.Types;

public class Message
{
    /// <summary>
    /// Unique message identifier inside this chat; 
    /// 0 for ephemeral messages. In specific instances (e.g., a message containing a video sent to a big chat), 
    /// the server might automatically schedule a message instead of sending it immediately. 
    /// In such cases, this field will be 0 and the relevant message will be unusable until it is actually sent.
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// Optional. Unique identifier of a message thread or forum topic to which the message belongs; 
    /// for supergroups and private chats only
    /// </summary>
    public User? From { get; set; }

    public string? Text { get; set; }

    public required Chat Chat { get; set; }
}
