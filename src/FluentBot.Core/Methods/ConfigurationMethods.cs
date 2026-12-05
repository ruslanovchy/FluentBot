using FluentBot.Core.Requests;

namespace FluentBot.Core.Methods;

public static class ConfigurationMethods
{
    public static async Task SetWebhook(this ITelegramBotClient client, 
        string url, 
        string[] allowedUpdates, 
        string secretToken)
    {

    }

    /// <summary>
    /// Use this method to remove webhook integration if you decide to switch back to getUpdates. Returns True on success.
    /// </summary>
    /// <param name="dropPendingUpdates">Pass True to drop all pending updates</param>
    /// <returns></returns>
    public static async Task DeleteWebhook(this ITelegramBotClient client,
        bool? dropPendingUpdates = null)
    {
        await client.SendRequest(new DeleteWebhookRequest()
        {
            DropPendingUpdates = dropPendingUpdates
        });
    }
}
