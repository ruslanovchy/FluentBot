using System.Text.Json.Serialization;

namespace FluentBot.Core.Requests;

public class RequestResult
{
    [JsonPropertyName("ok")]
    public bool Ok { get; set; }

    [JsonPropertyName("error_code")]
    public int ErrorCode { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public class RequestResult<T> : RequestResult
{
    [JsonPropertyName("result")]
    public T? Result { get; set; }
}
