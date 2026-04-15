using System.Text.Json;
using Api.Abstractions;
using Api.Extensions;
using Application.Abstractions.Webhooks;
using Application.Webhooks.IngestEvent;
using NanoMediator;

namespace Api.Endpoints;

public sealed class WebhookEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/webhooks/{provider}", HandleWebhookAsync)
            .WithName("IngestWebhook")
            .WithTags("Webhooks")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .WithDescription("Receives and processes webhook events from external providers.");
    }

    private static async Task<IResult> HandleWebhookAsync(
        string provider,
        HttpRequest request,
        IWebhookSignatureValidator signatureValidator,
        ISender sender,
        IConfiguration configuration,
        ILogger<WebhookEndpoints> logger,
        CancellationToken ct)
    {
        // 1. Read raw body
        request.EnableBuffering();
        using var reader = new StreamReader(request.Body);
        var rawBody = await reader.ReadToEndAsync(ct);

        if (string.IsNullOrWhiteSpace(rawBody))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "InvalidPayload",
                detail: "Request body is empty.");
        }

        // 2. Validate signature
        var signatureHeader = request.Headers["X-Webhook-Signature"].FirstOrDefault();
        var secret = configuration[$"Webhooks:{provider}:Secret"];

        if (string.IsNullOrEmpty(secret))
        {
            logger.LogError("No webhook secret configured for provider {Provider}", provider);
            return Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "ConfigurationError",
                detail: "Webhook provider is not configured.");
        }

        if (string.IsNullOrEmpty(signatureHeader) ||
            !signatureValidator.Validate(rawBody, signatureHeader, secret))
        {
            logger.LogWarning(
                "Invalid webhook signature from provider {Provider}",
                provider);
            return Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "InvalidSignature",
                detail: "Webhook signature validation failed.");
        }

        // 3. Parse event metadata from payload
        string providerEventId;
        string eventType;
        try
        {
            using var doc = JsonDocument.Parse(rawBody);
            var root = doc.RootElement;

            providerEventId = root.GetProperty("id").GetString()
                ?? throw new JsonException("Missing 'id' property.");
            eventType = root.GetProperty("type").GetString()
                ?? throw new JsonException("Missing 'type' property.");
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Failed to parse webhook payload from {Provider}", provider);
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "InvalidPayload",
                detail: $"Could not parse webhook payload: {ex.Message}");
        }

        // 4. Dispatch to handler
        var command = new IngestWebhookEventCommand(provider, providerEventId, eventType, rawBody);
        var result = await sender.Send(command, ct);

        // 5. Map result to HTTP response
        return ApiResultHelper.ToResponse(result);
    }
}
