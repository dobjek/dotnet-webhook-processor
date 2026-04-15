namespace Application.Webhooks.Handlers;

/// <summary>
/// Routes webhook events to the appropriate <see cref="IEventTypeHandler"/>
/// based on event type. Follows the open-closed principle: add new handlers
/// without modifying the dispatcher.
/// </summary>
public sealed class EventHandlerRegistry
{
    private readonly Dictionary<string, IEventTypeHandler> _handlers;

    public EventHandlerRegistry(IEnumerable<IEventTypeHandler> handlers)
    {
        _handlers = handlers.ToDictionary(
            h => h.EventType,
            StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Resolves a handler for the given event type, or null if no handler is registered.
    /// Unhandled event types are logged and acknowledged (prevents provider retry storms).
    /// </summary>
    public IEventTypeHandler? Resolve(string eventType)
        => _handlers.GetValueOrDefault(eventType);
}
