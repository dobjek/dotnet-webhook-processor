using Application.Abstractions.Webhooks;
using Application.Common.Error;
using Application.Webhooks.Handlers;
using Microsoft.Extensions.Logging;

namespace Application.Webhooks.ProcessEvent;

/// <summary>
/// Routes a webhook event to the appropriate handler based on event type.
/// Unhandled event types are logged and treated as success (prevents provider retries).
/// </summary>
public sealed class WebhookEventProcessor(
    EventHandlerRegistry registry,
    ILogger<WebhookEventProcessor> logger) : IWebhookEventProcessor
{
    public async Task<Result> ProcessAsync(WebhookEvent webhookEvent, CancellationToken ct)
    {
        var handler = registry.Resolve(webhookEvent.EventType);

        if (handler is null)
        {
            logger.LogWarning(
                "No handler registered for {Provider} event type {EventType}",
                webhookEvent.Provider,
                webhookEvent.EventType);

            return Result.Success();
        }

        try
        {
            await handler.HandleAsync(webhookEvent, ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Handler failed for {Provider} event {EventType} ({ProviderEventId})",
                webhookEvent.Provider,
                webhookEvent.EventType,
                webhookEvent.ProviderEventId);

            return Result.Failure(Error.InternalError(ex.Message));
        }
    }
}
