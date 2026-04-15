# .NET Webhook Processor Template

A production-ready template for reliable webhook processing in .NET 10. Demonstrates signature validation, idempotent event handling, audit logging, and ProblemDetails error responses using Clean Architecture and CQRS.

## Architecture

```
Webhook Request
     |
     v
[Signature Validation] -- fail --> 401 Unauthorized
     |
     | pass
     v
[Audit Logging] ---------> EventAudit record created
     |
     v
[Idempotency Check] ---- duplicate --> 200 OK (skip)
     |
     | new event
     v
[Handler Registry] ----- no handler --> 200 OK (log + skip)
     |
     | handler found
     v
[Event Handler] -------- success --> Mark processed, 200 OK
     |
     | exception
     v
[Mark Failed] ----------> 500 with ProblemDetails
```

## Project Structure

```
src/
  Application/          # Business logic, CQRS commands, handler registry
    Abstractions/       # Interfaces (webhooks, messaging)
    Common/Error/       # Result pattern, Error types
    Webhooks/           # Ingestion pipeline, event models, handlers
  Infrastructure/       # Implementations (HMAC validator, in-memory store)
  Api/                  # Minimal API endpoints, ProblemDetails mapping
```

**Layer dependencies:** Api --> Application <-- Infrastructure (Clean Architecture)

## Key Patterns

### 1. Signature Validation (HMAC-SHA256)

Every incoming webhook is validated against a shared secret before processing. The `HmacSignatureValidator` uses constant-time comparison (`CryptographicOperations.FixedTimeEquals`) to prevent timing attacks.

```
Header: X-Webhook-Signature: sha256=<hex-encoded-hmac>
```

Secrets are configured per provider in `appsettings.json`:

```json
{
  "Webhooks": {
    "payment-provider": {
      "Secret": "whsec_your_webhook_secret_here"
    }
  }
}
```

### 2. Idempotent Event Processing

Webhook providers often retry delivery. The pipeline checks `IEventAuditRepository.ExistsAsync()` before processing. If the event has already been seen, it returns 200 OK without re-processing. This is critical for payment webhooks where duplicate processing could charge a customer twice.

### 3. Audit Logging

Every event is persisted to an audit log (via `IEventAuditRepository`) regardless of processing outcome. Each audit record tracks:
- `EventId` and `EventType` from the provider
- `ReceivedAtUtc` timestamp
- `RawPayload` for debugging and replay
- `Processed` flag and `Error` message

### 4. Event Handler Registry (Open-Closed Principle)

New event types are handled by implementing `IEventTypeHandler` and registering in DI. No changes to the dispatcher are needed:

```csharp
public sealed class RefundIssuedHandler(
    ILogger<RefundIssuedHandler> logger) : IEventTypeHandler
{
    public string EventType => "refund.issued";

    public Task HandleAsync(WebhookEvent webhookEvent, CancellationToken ct)
    {
        logger.LogInformation("Refund issued: {EventId}", webhookEvent.EventId);
        // Your business logic here
        return Task.CompletedTask;
    }
}
```

Then register it in `Application/DependencyInjection.cs`:

```csharp
services.AddSingleton<IEventTypeHandler, RefundIssuedHandler>();
```

Unhandled event types are logged and acknowledged with 200 OK (prevents provider retry storms).

### 5. ProblemDetails Error Responses

All error responses follow RFC 9457 (ProblemDetails). Error detail visibility is environment-aware: full details in Development, generic messages in Production.

## Running Locally

```bash
dotnet run --project src/Api
```

The API starts at `https://localhost:5001` (or `http://localhost:5000`). Swagger UI is available at `/swagger` in Development mode.

### Testing with curl

Generate a signature and send a test webhook:

```bash
# Variables
SECRET="whsec_your_webhook_secret_here"
PAYLOAD='{"id":"evt_123","type":"order.completed","created_at":"2026-01-15T10:30:00Z","data":{"order_id":"ord_456","amount":2999}}'

# Generate HMAC-SHA256 signature
SIGNATURE=$(echo -n "$PAYLOAD" | openssl dgst -sha256 -hmac "$SECRET" | sed 's/.*= //')

# Send the webhook
curl -X POST http://localhost:5000/api/webhooks/payment-provider \
  -H "Content-Type: application/json" \
  -H "X-Webhook-Signature: sha256=$SIGNATURE" \
  -d "$PAYLOAD"
```

### Testing with PowerShell

```powershell
$secret = "whsec_your_webhook_secret_here"
$payload = '{"id":"evt_123","type":"order.completed","created_at":"2026-01-15T10:30:00Z","data":{"order_id":"ord_456","amount":2999}}'

$hmac = New-Object System.Security.Cryptography.HMACSHA256
$hmac.Key = [System.Text.Encoding]::UTF8.GetBytes($secret)
$hash = $hmac.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($payload))
$signature = "sha256=" + [System.BitConverter]::ToString($hash).Replace("-","").ToLower()

Invoke-RestMethod -Uri "http://localhost:5000/api/webhooks/payment-provider" `
  -Method POST `
  -ContentType "application/json" `
  -Headers @{ "X-Webhook-Signature" = $signature } `
  -Body $payload
```

## Expected Webhook Payload Format

The endpoint expects a JSON payload with at minimum:

```json
{
  "id": "evt_unique_event_id",
  "type": "order.completed",
  "created_at": "2026-01-15T10:30:00Z",
  "data": { }
}
```

| Field | Required | Description |
|---|---|---|
| `id` | Yes | Unique event identifier (used for idempotency) |
| `type` | Yes | Event type string (used for handler routing) |
| `created_at` | No | Event creation timestamp (defaults to `UtcNow`) |
| `data` | No | Event-specific payload (available in handler) |

## Production Considerations

This template uses in-memory storage for simplicity. For production:

1. **Replace `InMemoryEventAuditRepository`** with a database-backed implementation (PostgreSQL, SQL Server, etc.) to survive restarts and support horizontal scaling.

2. **Configure secrets securely** using environment variables, Azure Key Vault, or AWS Secrets Manager instead of `appsettings.json`.

3. **Add retry logic** for transient failures in event handlers (e.g., Polly).

4. **Add rate limiting** to protect against webhook floods.

5. **Add authentication** if multiple providers share the same endpoint.

## Built With

- .NET 10
- MediatR (CQRS)
- Minimal APIs
- Swashbuckle (OpenAPI/Swagger)

## Author

Built by [Eugene Dobrenko](https://github.com/dobjek)
