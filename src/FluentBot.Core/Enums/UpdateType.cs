using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<UpdateType>))]
public enum UpdateType
{
    [EnumMember(Value = "message")]
    [JsonStringEnumMemberName("message")]
    Message,

    [EnumMember(Value = "edited_message")]
    [JsonStringEnumMemberName("edited_message")]
    EditedMessage,

    [EnumMember(Value = "channel_post")]
    [JsonStringEnumMemberName("channel_post")]
    ChannelPost,

    [EnumMember(Value = "edited_channel_post")]
    [JsonStringEnumMemberName("edited_channel_post")]
    EditedChannelPost,

    [EnumMember(Value = "guest_message")]
    [JsonStringEnumMemberName("guest_message")]
    GuestMessage,

    [EnumMember(Value = "stopped_message_generation")]
    [JsonStringEnumMemberName("stopped_message_generation")]
    StoppedMessageGeneration,

    [EnumMember(Value = "business_connection")]
    [JsonStringEnumMemberName("business_connection")]
    BusinessConnection,

    [EnumMember(Value = "business_message")]
    [JsonStringEnumMemberName("business_message")]
    BusinessMessage,

    [EnumMember(Value = "edited_business_message")]
    [JsonStringEnumMemberName("edited_business_message")]
    EditedBusinessMessage,

    [EnumMember(Value = "deleted_business_messages")]
    [JsonStringEnumMemberName("deleted_business_messages")]
    DeletedBusinessMessages,

    [EnumMember(Value = "message_reaction")]
    [JsonStringEnumMemberName("message_reaction")]
    MessageReaction,

    [EnumMember(Value = "message_reaction_count")]
    [JsonStringEnumMemberName("message_reaction_count")]
    MessageReactionCount,

    [EnumMember(Value = "inline_query")]
    [JsonStringEnumMemberName("inline_query")]
    InlineQuery,

    [EnumMember(Value = "chosen_inline_result")]
    [JsonStringEnumMemberName("chosen_inline_result")]
    ChosenInlineResult,

    [EnumMember(Value = "callback_query")]
    [JsonStringEnumMemberName("callback_query")]
    CallbackQuery,

    [EnumMember(Value = "widget_query")]
    [JsonStringEnumMemberName("widget_query")]
    WidgetQuery,

    [EnumMember(Value = "shared_widget_query")]
    [JsonStringEnumMemberName("shared_widget_query")]
    SharedWidgetQuery,

    [EnumMember(Value = "shipping_query")]
    [JsonStringEnumMemberName("shipping_query")]
    ShippingQuery,

    [EnumMember(Value = "pre_checkout_query")]
    [JsonStringEnumMemberName("pre_checkout_query")]
    PreCheckoutQuery,

    [EnumMember(Value = "purchased_paid_media")]
    [JsonStringEnumMemberName("purchased_paid_media")]
    PurchasedPaidMedia,

    [EnumMember(Value = "subscription")]
    [JsonStringEnumMemberName("subscription")]
    Subscription,

    [EnumMember(Value = "poll")]
    [JsonStringEnumMemberName("poll")]
    Poll,

    [EnumMember(Value = "poll_answer")]
    [JsonStringEnumMemberName("poll_answer")]
    PollAnswer,

    [EnumMember(Value = "my_chat_member")]
    [JsonStringEnumMemberName("my_chat_member")]
    MyChatMember,

    [EnumMember(Value = "chat_member")]
    [JsonStringEnumMemberName("chat_member")]
    ChatMember,

    [EnumMember(Value = "chat_join_request")]
    [JsonStringEnumMemberName("chat_join_request")]
    ChatJoinRequest,

    [EnumMember(Value = "chat_boost")]
    [JsonStringEnumMemberName("chat_boost")]
    ChatBoost,

    [EnumMember(Value = "removed_chat_boost")]
    [JsonStringEnumMemberName("removed_chat_boost")]
    RemovedChatBoost,

    [EnumMember(Value = "managed_bot")]
    [JsonStringEnumMemberName("managed_bot")]
    ManagedBot
}

