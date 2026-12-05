using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object contains information about a message that is being replied to, which may come from another
/// chat or forum topic.
/// </summary>
public class ExternalReplyInfo
{
    /// <summary>
    /// Origin of the message replied to by the given message
    /// </summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public MessageOrigin Origin { get; set; } = null!;

    /// <summary>
    /// Optional. Chat the original message belongs to. Available only if the chat is a supergroup or a channel.
    /// </summary>
    [JsonPropertyName("chat")]
    public Chat? Chat { get; set; }

    /// <summary>
    /// Optional. Unique message identifier inside the original chat. Available only if the original chat is a
    /// supergroup or a channel.
    /// </summary>
    [JsonPropertyName("message_id")]
    public int? MessageId { get; set; }

    /// <summary>
    /// Optional. Options used for link preview generation for the original message, if it is a text message
    /// </summary>
    [JsonPropertyName("link_preview_options")]
    public LinkPreviewOptions? LinkPreviewOptions { get; set; }

    /// <summary>
    /// Optional. Message is an animation, information about the animation
    /// </summary>
    [JsonPropertyName("animation")]
    public Animation? Animation { get; set; }

    /// <summary>
    /// Optional. Message is an audio file, information about the file
    /// </summary>
    [JsonPropertyName("audio")]
    public Audio? Audio { get; set; }

    /// <summary>
    /// Optional. Message is a general file, information about the file
    /// </summary>
    [JsonPropertyName("document")]
    public Document? Document { get; set; }

    /// <summary>
    /// Optional. Message is a live photo, information about the live photo
    /// </summary>
    [JsonPropertyName("live_photo")]
    public LivePhoto? LivePhoto { get; set; }

    /// <summary>
    /// Optional. Message contains paid media; information about the paid media
    /// </summary>
    [JsonPropertyName("paid_media")]
    public PaidMediaInfo? PaidMedia { get; set; }

    /// <summary>
    /// Optional. Message is a photo, available sizes of the photo
    /// </summary>
    [JsonPropertyName("photo")]
    public IEnumerable<PhotoSize>? Photo { get; set; }

    /// <summary>
    /// Optional. Message is a sticker, information about the sticker
    /// </summary>
    [JsonPropertyName("sticker")]
    public Sticker? Sticker { get; set; }

    /// <summary>
    /// Optional. Message is a forwarded story
    /// </summary>
    [JsonPropertyName("story")]
    public Story? Story { get; set; }

    /// <summary>
    /// Optional. Message is a video, information about the video
    /// </summary>
    [JsonPropertyName("video")]
    public Video? Video { get; set; }

    /// <summary>
    /// Optional. Message is a video note , information about the video message
    /// </summary>
    [JsonPropertyName("video_note")]
    public VideoNote? VideoNote { get; set; }

    /// <summary>
    /// Optional. Message is a voice message, information about the file
    /// </summary>
    [JsonPropertyName("voice")]
    public Voice? Voice { get; set; }

    /// <summary>
    /// Optional. Message is an HTML widget, information about the widget
    /// </summary>
    [JsonPropertyName("widget")]
    public Widget? Widget { get; set; }

    /// <summary>
    /// Optional. True , if the message media is covered by a spoiler animation
    /// </summary>
    [JsonPropertyName("has_media_spoiler")]
    public bool? HasMediaSpoiler { get; set; }

    /// <summary>
    /// Optional. Message is a checklist
    /// </summary>
    [JsonPropertyName("checklist")]
    public Checklist? Checklist { get; set; }

    /// <summary>
    /// Optional. Message is a shared contact, information about the contact
    /// </summary>
    [JsonPropertyName("contact")]
    public Contact? Contact { get; set; }

    /// <summary>
    /// Optional. Message is a dice with random value
    /// </summary>
    [JsonPropertyName("dice")]
    public Dice? Dice { get; set; }

    /// <summary>
    /// Optional. Message is a game, information about the game. More about games »
    /// </summary>
    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    /// <summary>
    /// Optional. Message is a scheduled giveaway, information about the giveaway
    /// </summary>
    [JsonPropertyName("giveaway")]
    public Giveaway? Giveaway { get; set; }

    /// <summary>
    /// Optional. A giveaway with public winners was completed
    /// </summary>
    [JsonPropertyName("giveaway_winners")]
    public GiveawayWinners? GiveawayWinners { get; set; }

    /// <summary>
    /// Optional. Message is an invoice for a payment , information about the invoice. More about payments »
    /// </summary>
    [JsonPropertyName("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>
    /// Optional. Message is a shared location, information about the location
    /// </summary>
    [JsonPropertyName("location")]
    public Location? Location { get; set; }

    /// <summary>
    /// Optional. Message is a native poll, information about the poll
    /// </summary>
    [JsonPropertyName("poll")]
    public Poll? Poll { get; set; }

    /// <summary>
    /// Optional. Message is a venue, information about the venue
    /// </summary>
    [JsonPropertyName("venue")]
    public Venue? Venue { get; set; }
}
