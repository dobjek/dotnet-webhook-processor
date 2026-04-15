using System.Collections.Concurrent;
using Application.Abstractions.Webhooks;
using Application.Webhooks;

namespace Infrastructure.Webhooks;

/// <summary>
/// In-memory implementation of <see cref="IWebhookEventStore"/>.
///
/// Suitable for demos and development. In production, replace with a
/// database-backed implementation (PostgreSQL, SQL Server, etc.) to survive
/// restarts and support multi-instance deployments.
///
/// Idempotency is enforced by tracking (provider, providerEventId) pairs.
/// Duplicate events return null from <see cref="CreateEventAsync"/>.
/// </summary>
public sealed class InMemoryEventStore : IWebhookEventStore
{
    private readonly ConcurrentDictionary<string, WebhookEvent> _events = new();
    private readonly ConcurrentBag<WebhookEventAudit> _auditLog = [];
    private int _nextEventId;

    public Task<WebhookEventAudit> AuditAsync(
        string provider,
        string providerEventId,
        string eventType,
        string payload,
        CancellationToken ct)
    {
        var audit = new WebhookEventAudit
        {
            Id = Interlocked.Increment(ref _nextEventId),
            Provider = provider,
            ProviderEventId = providerEventId,
            EventType = eventType,
            RawPayload = payload,
            ReceivedAtUtc = DateTime.UtcNow
        };

        _auditLog.Add(audit);
        return Task.FromResult(audit);
    }

    public Task<WebhookEvent?> CreateEventAsync(WebhookEvent webhookEvent, CancellationToken ct)
    {
        // Idempotency key: provider + provider event ID
        var key = $"{webhookEvent.Provider}:{webhookEvent.ProviderEventId}";

        webhookEvent.Id = Interlocked.Increment(ref _nextEventId);

        if (!_events.TryAdd(key, webhookEvent))
        {
            // Duplicate — another event with this provider+ID already exists
            return Task.FromResult<WebhookEvent?>(null);
        }

        return Task.FromResult<WebhookEvent?>(webhookEvent);
    }

    public Task MarkProcessedAsync(int eventId, CancellationToken ct)
    {
        var evt = FindById(eventId);
        if (evt is not null)
            evt.ProcessedAtUtc = DateTime.UtcNow;

        return Task.CompletedTask;
    }

    public Task MarkFailedAsync(int eventId, string error, CancellationToken ct)
    {
        var evt = FindById(eventId);
        if (evt is not null)
            evt.ErrorMessage = error;

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<WebhookEventAudit>> GetAuditLogAsync(int limit, CancellationToken ct)
    {
        var results = _auditLog
            .OrderByDescending(a => a.ReceivedAtUtc)
            .Take(limit)
            .ToList();

        return Task.FromResult<IReadOnlyList<WebhookEventAudit>>(results);
    }

    public Task<WebhookEvent?> GetEventByIdAsync(int eventId, CancellationToken ct)
    {
        return Task.FromResult(FindById(eventId));
    }

    private WebhookEvent? FindById(int eventId)
    {
        return _events.Values.FirstOrDefault(e => e.Id == eventId);
    }
}
