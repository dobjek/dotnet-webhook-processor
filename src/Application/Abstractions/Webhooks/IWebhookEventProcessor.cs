using Application.Common.Error;
using Application.Webhooks;

namespace Application.Abstractions.Webhooks;

/// <summary>
/// Processes a validated webhook event through business logic handlers.
/// Implementations dispatch by event type to specific handler methods.
/// </summary>
public interface IWebhookEventProcessor
{
    /// <summary>
    /// Routes and processes the webhook event based on its event type.
    /// </summary>
    Task<Result> ProcessAsync(WebhookEvent webhookEvent, CancellationToken ct);
}
