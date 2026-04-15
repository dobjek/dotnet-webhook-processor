namespace Application.Webhooks;

/// <summary>
/// Represents a webhook event from any provider (Stripe, GitHub, Shopify, etc.).
/// The provider + provider event ID pair forms a natural idempotency key.
/// </summary>
public sealed class WebhookEvent
{
    /// <summary>
    /// Internal auto-increment identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The webhook provider name (e.g., "stripe", "github", "shopify").
    /// </summary>
    public required string Provider { get; init; }

    /// <summary>
    /// The provider-assigned unique event identifier (e.g., "evt_1234abc").
    /// Combined with Provider, forms the idempotency key.
    /// </summary>
    public required string ProviderEventId { get; init; }

    /// <summary>
    /// The event type (e.g., "payment.completed", "push", "order.created").
    /// Used to route to the appropriate handler.
    /// </summary>
    public required string EventType { get; init; }

    /// <summary>
    /// The raw JSON payload as received from the provider.
    /// </summary>
    public required string Payload { get; init; }

    /// <summary>
    /// When the event was received by this system (UTC).
    /// </summary>
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// When the event was successfully processed (UTC). Null if not yet processed.
    /// </summary>
    public DateTime? ProcessedAtUtc { get; set; }

    /// <summary>
    /// Error message if processing failed. Null on success or if not yet processed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}
