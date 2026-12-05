using System.Text.Json.Serialization;

namespace FluentBot.Core.Types;

/// <summary>
/// Describes Telegram Passport data shared with the bot by the user.
/// </summary>
public class PassportData
{
    /// <summary>
    /// Array with information shared with the bot about documents and other Telegram Passport elements
    /// </summary>
    [JsonPropertyName("data")]
    [JsonRequired]
    public IEnumerable<EncryptedPassportElement> Data { get; set; } = [];

    /// <summary>
    /// Encrypted credentials required to decrypt the data
    /// </summary>
    [JsonPropertyName("credentials")]
    [JsonRequired]
    public EncryptedCredentials Credentials { get; set; } = null!;
}
