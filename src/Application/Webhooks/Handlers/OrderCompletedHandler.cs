using Microsoft.Extensions.Logging;

namespace Application.Webhooks.Handlers;

/// <summary>
/// Handles "order.completed" webhook events.
/// Replace the body with your actual business logic (e.g., fulfill order, send confirmation).
/// </summary>
public sealed class OrderCompletedHandler(
    ILogger<OrderCompletedHandler> logger) : IEventTypeHandler
{
    public string EventType => "order.completed";

    public Task HandleAsync(WebhookEvent webhookEvent, CancellationToken ct)
    {
        logger.LogInformation(
            "Processing order completed: {ProviderEventId} from {Provider}",
            webhookEvent.ProviderEventId,
            webhookEvent.Provider);

        // TODO: Add your business logic here.
        // Examples:
        //   - Update order status in the database
        //   - Send confirmation email
        //   - Trigger fulfillment workflow

        return Task.CompletedTask;
    }
}
