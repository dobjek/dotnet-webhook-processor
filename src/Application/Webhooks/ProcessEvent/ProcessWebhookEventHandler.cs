using Application.Abstractions.Webhooks;
using Application.Common.Error;
using Microsoft.Extensions.Logging;
using NanoMediator;

namespace Application.Webhooks.ProcessEvent;

/// <summary>
/// Replays a previously ingested webhook event through the processing pipeline.
/// Used for recovery when an event failed during initial processing.
/// </summary>
public sealed class ProcessWebhookEventHandler(
    IWebhookEventStore store,
    IWebhookEventProcessor processor,
    ILogger<ProcessWebhookEventHandler> logger)
    : IRequestHandler<ProcessWebhookEventCommand, Result>
{
    public async Task<Result> Handle(
        ProcessWebhookEventCommand cmd,
        CancellationToken cancellationToken)
    {
        var webhookEvent = await store.GetEventByIdAsync(cmd.EventId, cancellationToken);

        if (webhookEvent is null)
            return Result.Failure(Error.NotFound("WebhookEvent.NotFound",
                $"Webhook event with ID {cmd.EventId} not found."));

        logger.LogInformation(
            "Replaying {Provider} event {EventType} ({ProviderEventId})",
            webhookEvent.Provider, webhookEvent.EventType, webhookEvent.ProviderEventId);

        var result = await processor.ProcessAsync(webhookEvent, cancellationToken);

        if (result.IsFailure)
        {
            await store.MarkFailedAsync(webhookEvent.Id, result.Error!.Description, cancellationToken);
            return result;
        }

        await store.MarkProcessedAsync(webhookEvent.Id, cancellationToken);

        logger.LogInformation(
            "Replay succeeded for {Provider} event {EventType} ({ProviderEventId})",
            webhookEvent.Provider, webhookEvent.EventType, webhookEvent.ProviderEventId);

        return Result.Success();
    }
}
