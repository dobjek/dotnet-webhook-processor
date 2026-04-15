using Application.Abstractions.Webhooks;
using Application.Common.Error;
using Microsoft.Extensions.Logging;
using NanoMediator;

namespace Application.Webhooks.IngestEvent;

/// <summary>
/// Handles webhook event ingestion — the synchronous stage of the pipeline.
///
/// Flow:
/// 1. Audit the raw event (always, regardless of outcome)
/// 2. Create an event record (returns null if duplicate — idempotent)
/// 3. Dispatch to the event processor for business logic
/// 4. Mark processed on success, mark failed on error
///
/// Duplicates are swallowed with a 200 OK to prevent provider retries.
/// </summary>
public sealed class IngestWebhookEventHandler(
    IWebhookEventStore store,
    IWebhookEventProcessor processor,
    ILogger<IngestWebhookEventHandler> logger)
    : IRequestHandler<IngestWebhookEventCommand, Result<WebhookIngestionResult>>
{
    public async Task<Result<WebhookIngestionResult>> Handle(
        IngestWebhookEventCommand cmd,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Always audit the raw event — append-only, never fails
            var audit = await store.AuditAsync(
                cmd.Provider, cmd.ProviderEventId, cmd.EventType, cmd.Payload, cancellationToken);

            // 2. Create event record (idempotent — returns null if duplicate)
            var created = await store.CreateEventAsync(new WebhookEvent
            {
                Provider = cmd.Provider,
                ProviderEventId = cmd.ProviderEventId,
                EventType = cmd.EventType,
                Payload = cmd.Payload
            }, cancellationToken);

            if (created is null)
            {
                logger.LogInformation(
                    "Duplicate {Provider} event {ProviderEventId} swallowed",
                    cmd.Provider, cmd.ProviderEventId);

                audit.WasDuplicate = true;
                return Result<WebhookIngestionResult>.Success(new WebhookIngestionResult(Duplicate: true));
            }

            // 3. Process the event through business logic handlers
            var result = await processor.ProcessAsync(created, cancellationToken);

            if (result.IsFailure)
            {
                await store.MarkFailedAsync(created.Id, result.Error!.Description, cancellationToken);

                logger.LogWarning(
                    "Failed to process {Provider} event {EventType} ({ProviderEventId}): {Error}",
                    cmd.Provider, cmd.EventType, cmd.ProviderEventId, result.Error.Description);

                return Result<WebhookIngestionResult>.Failure(result.Error);
            }

            // 4. Mark processed on success
            await store.MarkProcessedAsync(created.Id, cancellationToken);

            logger.LogInformation(
                "Processed {Provider} event {EventType} ({ProviderEventId})",
                cmd.Provider, cmd.EventType, cmd.ProviderEventId);

            return Result<WebhookIngestionResult>.Success(new WebhookIngestionResult(Duplicate: false));
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Unhandled error ingesting {Provider} event {ProviderEventId}",
                cmd.Provider, cmd.ProviderEventId);

            return Result<WebhookIngestionResult>.Failure(Error.InternalError(ex.Message));
        }
    }
}
