using System.Text.Json;

namespace Assignment2;

// Don't deserialize the whole payload into one model. If metadata changes
// type, that throws and we lose CustomerId / status / amount as well.
public sealed class WebhookProcessor
{
    private readonly Action<string> _logWarning;

    public WebhookProcessor(Action<string> logWarning)
    {
        _logWarning = logWarning;
    }

    public CustomerSubscription ProcessPayload(string jsonInput)
    {
        using var document = JsonDocument.Parse(jsonInput);
        var root = document.RootElement;

        var subscription = new CustomerSubscription(
            root.GetProperty("CustomerId").GetString()!,
            root.GetProperty("SubscriptionStatus").GetString()!,
            root.GetProperty("TotalAmount").GetDecimal());

        WarnIfMetadataDrifted(root, subscription.CustomerId);
        return subscription;
    }

    private void WarnIfMetadataDrifted(JsonElement root, string customerId)
    {
        if (!root.TryGetProperty("metadata", out var metadata))
        {
            return;
        }

        try
        {
            metadata.Deserialize<Metadata>();
        }
        catch (JsonException)
        {
            _logWarning($"Schema Drift Warning | customer={customerId}");
            _logWarning($"Raw metadata JSON: {metadata.GetRawText()}");
        }
    }
}
