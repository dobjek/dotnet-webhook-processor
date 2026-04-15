namespace Application.Webhooks;

/// <summary>
/// Immutable audit record for every webhook event received.
/// Audits are created unconditionally — even if the event is a duplicate
/// or fails processing. This provides a complete history for debugging
/// and replay.
/// </summary>
public sealed class WebhookEventAudit
{
    /// <summary>
    /// Internal auto-increment identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The webhook provider name.
    /// </summary>
    public required string Provider { get; init; }

    /// <summary>
    /// The provider-assigned event identifier.
    /// </summary>
    public required string ProviderEventId { get; init; }

    /// <summary>
    /// The event type string.
    /// </summary>
    public required string EventType { get; init; }

    /// <summary>
    /// The raw JSON payload as received.
    /// </summary>
    public required string RawPayload { get; init; }

    /// <summary>
    /// When the event was received by this system (UTC).
    /// </summary>
    public DateTime ReceivedAtUtc { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Whether the event was a duplicate of an already-processed event.
    /// </summary>
    public bool WasDuplicate { get; set; }
}
