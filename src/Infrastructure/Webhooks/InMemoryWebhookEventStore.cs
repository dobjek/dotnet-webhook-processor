using System.Collections.Concurrent;
using Application.Abstractions.Webhooks;
using Application.Webhooks;

namespace Infrastructure.Webhooks;

/// <summary>
/// In-memory implementation of the webhook event store.
/// Suitable for development and testing. Replace with a database-backed
/// implementation (e.g., PostgreSQL, SQL Server) for production use.
/// </summary>
public sealed class InMemoryWebhookEventStore : IWebhookEventStore
{
    private readonly ConcurrentDictionary<string, WebhookEvent> _events = new();
    private readonly ConcurrentBag<WebhookEventAudit> _audits = new();
    private int _nextEventId;
    private int _nextAuditId;

    public Task<WebhookEventAudit> AuditAsync(
        string provider,
        string providerEventId,
        string eventType,
        string payload,
        CancellationToken ct)
    {
        var audit = new WebhookEventAudit
        {
            Id = Interlocked.Increment(ref _nextAuditId),
            Provider = provider,
            ProviderEventId = providerEventId,
            EventType = eventType,
            RawPayload = payload,
            ReceivedAtUtc = DateTime.UtcNow
        };

        _audits.Add(audit);
        return Task.FromResult(audit);
    }

    public Task<WebhookEvent?> CreateEventAsync(WebhookEvent webhookEvent, CancellationToken ct)
    {
        var key = $"{webhookEvent.Provider}:{webhookEvent.ProviderEventId}";

        if (_events.ContainsKey(key))
            return Task.FromResult<WebhookEvent?>(null);

        webhookEvent.Id = Interlocked.Increment(ref _nextEventId);

        if (!_events.TryAdd(key, webhookEvent))
            return Task.FromResult<WebhookEvent?>(null);

        return Task.FromResult<WebhookEvent?>(webhookEvent);
    }

    public Task MarkProcessedAsync(int eventId, CancellationToken ct)
    {
        var evt = _events.Values.FirstOrDefault(e => e.Id == eventId);
        if (evt is not null)
        {
            evt.ProcessedAtUtc = DateTime.UtcNow;
        }

        return Task.CompletedTask;
    }

    public Task MarkFailedAsync(int eventId, string error, CancellationToken ct)
    {
        var evt = _events.Values.FirstOrDefault(e => e.Id == eventId);
        if (evt is not null)
        {
            evt.ErrorMessage = error;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<WebhookEventAudit>> GetAuditLogAsync(int limit, CancellationToken ct)
    {
        var result = _audits
            .OrderByDescending(a => a.ReceivedAtUtc)
            .Take(limit)
            .ToList() as IReadOnlyList<WebhookEventAudit>;

        return Task.FromResult(result);
    }

    public Task<WebhookEvent?> GetEventByIdAsync(int eventId, CancellationToken ct)
    {
        var evt = _events.Values.FirstOrDefault(e => e.Id == eventId);
        return Task.FromResult(evt);
    }
}
