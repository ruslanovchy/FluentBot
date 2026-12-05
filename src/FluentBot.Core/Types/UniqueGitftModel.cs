using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

public class UniqueGitftModel
{
    /// <summary>
    /// Name of the model
    /// </summary>
    [JsonPropertyName("name")]
    [JsonRequired]
    public string Name { get; set; } = null!;

    public int MyProperty { get; set; }
}
