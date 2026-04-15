using Application.Abstractions.Messaging;

namespace Application.Webhooks.ProcessEvent;

/// <summary>
/// Command to replay/reprocess a previously ingested webhook event.
/// Used by the admin replay endpoint to recover from failed processing.
/// </summary>
public sealed record ProcessWebhookEventCommand(int EventId) : ICommand;
