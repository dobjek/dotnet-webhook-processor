using Application.Abstractions.Messaging;

namespace Application.Webhooks.IngestEvent;

/// <summary>
/// Command to ingest a validated webhook event.
/// Stage 1 of the 2-stage pipeline: receives the raw event, audits it,
/// checks for duplicates, and dispatches to the event processor.
/// </summary>
public sealed record IngestWebhookEventCommand(
    string Provider,
    string ProviderEventId,
    string EventType,
    string Payload) : ICommand<WebhookIngestionResult>;

/// <summary>
/// Result of webhook ingestion indicating whether the event was new or a duplicate.
/// </summary>
public sealed record WebhookIngestionResult(bool Duplicate);
