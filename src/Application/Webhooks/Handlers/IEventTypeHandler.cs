namespace Application.Webhooks.Handlers;

/// <summary>
/// Handles a specific webhook event type.
/// Implement this interface and register it in DI to handle new event types.
/// The <see cref="EventType"/> property is used by <see cref="EventHandlerRegistry"/>
/// to route events to the correct handler.
/// </summary>
public interface IEventTypeHandler
{
    /// <summary>
    /// The event type this handler processes (e.g., "order.completed").
    /// Must be unique across all registered handlers.
    /// </summary>
    string EventType { get; }

    /// <summary>
    /// Processes the webhook event.
    /// </summary>
    Task HandleAsync(WebhookEvent webhookEvent, CancellationToken ct);
}
