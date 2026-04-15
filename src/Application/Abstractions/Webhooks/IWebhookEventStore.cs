using Application.Webhooks;

namespace Application.Abstractions.Webhooks;

/// <summary>
/// Persists webhook events for idempotency, audit, and replay.
/// Every received event is audited. Duplicate provider event IDs are detected
/// and silently swallowed to ensure at-least-once delivery is safe.
/// </summary>
public interface IWebhookEventStore
{
    /// <summary>
    /// Creates an audit record for the raw incoming event.
    /// Always succeeds — audits are append-only regardless of processing outcome.
    /// </summary>
    Task<WebhookEventAudit> AuditAsync(
        string provider,
        string providerEventId,
        string eventType,
        string payload,
        CancellationToken ct);

    /// <summary>
    /// Creates a webhook event record for processing.
    /// Returns null if a duplicate provider event ID is detected (idempotent).
    /// </summary>
    Task<WebhookEvent?> CreateEventAsync(WebhookEvent webhookEvent, CancellationToken ct);

    /// <summary>
    /// Marks an event as successfully processed.
    /// </summary>
    Task MarkProcessedAsync(int eventId, CancellationToken ct);

    /// <summary>
    /// Marks an event as failed with an error description.
    /// </summary>
    Task MarkFailedAsync(int eventId, string error, CancellationToken ct);

    /// <summary>
    /// Retrieves the most recent audit log entries.
    /// </summary>
    Task<IReadOnlyList<WebhookEventAudit>> GetAuditLogAsync(int limit, CancellationToken ct);

    /// <summary>
    /// Retrieves a specific event by its internal ID for replay.
    /// </summary>
    Task<WebhookEvent?> GetEventByIdAsync(int eventId, CancellationToken ct);
}
