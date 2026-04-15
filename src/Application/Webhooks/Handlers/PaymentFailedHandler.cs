using Microsoft.Extensions.Logging;

namespace Application.Webhooks.Handlers;

/// <summary>
/// Handles "payment.failed" webhook events.
/// Replace the body with your actual business logic (e.g., notify customer, retry logic).
/// </summary>
public sealed class PaymentFailedHandler(
    ILogger<PaymentFailedHandler> logger) : IEventTypeHandler
{
    public string EventType => "payment.failed";

    public Task HandleAsync(WebhookEvent webhookEvent, CancellationToken ct)
    {
        logger.LogWarning(
            "Payment failed for event {ProviderEventId} from {Provider}",
            webhookEvent.ProviderEventId,
            webhookEvent.Provider);

        // TODO: Add your business logic here.
        // Examples:
        //   - Send payment failure notification to customer
        //   - Schedule a retry attempt
        //   - Flag the order for manual review

        return Task.CompletedTask;
    }
}
