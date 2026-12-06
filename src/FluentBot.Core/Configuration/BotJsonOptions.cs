using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentBot.Core.Configuration;

public static class BotJsonOptions
{
    private static JsonSerializerOptions options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static JsonSerializerOptions Options => options;
}
