using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// This object describes a message that can be inaccessible to the bot. It can be one of
/// </summary>
[JsonConverter(typeof(MaybeInaccessibleMessageConverter))]
public abstract class MaybeInaccessibleMessage
{
}
/// <summary>
/// Converts MaybeInaccessibleMessage JSON based on the date field: date == 0 means the message is
/// inaccessible.
/// </summary>
public class MaybeInaccessibleMessageConverter : JsonConverter<MaybeInaccessibleMessage>
{
    public override MaybeInaccessibleMessage? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;

        return root.TryGetProperty("date", out var date) && date.ValueKind == JsonValueKind.Number && date.GetInt32() == 0
            ? root.Deserialize<InaccessibleMessage>(options)
            : root.Deserialize<Message>(options);
    }

    public override void Write(Utf8JsonWriter writer, MaybeInaccessibleMessage value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, value.GetType(), options);
}
