using Application.Abstractions.Webhooks;
using Application.Common.Error;
using Application.Webhooks;
using Application.Webhooks.IngestEvent;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests.Webhooks;

[TestClass]
public class IngestWebhookEventHandlerTests
{
    private Mock<IWebhookEventStore> _store = null!;
    private Mock<IWebhookEventProcessor> _processor = null!;
    private Mock<ILogger<IngestWebhookEventHandler>> _logger = null!;
    private IngestWebhookEventHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _store = new Mock<IWebhookEventStore>();
        _processor = new Mock<IWebhookEventProcessor>();
        _logger = new Mock<ILogger<IngestWebhookEventHandler>>();
        _handler = new IngestWebhookEventHandler(_store.Object, _processor.Object, _logger.Object);
    }

    [TestMethod]
    public async Task Handle_SuccessfulIngestion_CreatesEventAndMarksProcessed()
    {
        // Arrange
        var cmd = new IngestWebhookEventCommand("stripe", "evt_123", "order.completed", """{"id":"evt_123"}""");
        var audit = new WebhookEventAudit
        {
            Provider = cmd.Provider,
            ProviderEventId = cmd.ProviderEventId,
            EventType = cmd.EventType,
            RawPayload = cmd.Payload
        };
        var createdEvent = new WebhookEvent
        {
            Id = 1,
            Provider = cmd.Provider,
            ProviderEventId = cmd.ProviderEventId,
            EventType = cmd.EventType,
            Payload = cmd.Payload
        };

        _store.Setup(s => s.AuditAsync(cmd.Provider, cmd.ProviderEventId, cmd.EventType, cmd.Payload, It.IsAny<CancellationToken>()))
            .ReturnsAsync(audit);
        _store.Setup(s => s.CreateEventAsync(It.IsAny<WebhookEvent>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdEvent);
        _processor.Setup(p => p.ProcessAsync(createdEvent, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        // Act
        var result = await _handler.Handle(cmd, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsFalse(result.Value!.Duplicate);
        _store.Verify(s => s.MarkProcessedAsync(createdEvent.Id, It.IsAny<CancellationToken>()), Times.Once);
        _store.Verify(s => s.MarkFailedAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task Handle_DuplicateEvent_ReturnsSuccessWithDuplicateTrue()
    {
        // Arrange
        var cmd = new IngestWebhookEventCommand("stripe", "evt_dup", "order.completed", """{"id":"evt_dup"}""");
        var audit = new WebhookEventAudit
        {
            Provider = cmd.Provider,
            ProviderEventId = cmd.ProviderEventId,
            EventType = cmd.EventType,
            RawPayload = cmd.Payload
        };

        _store.Setup(s => s.AuditAsync(cmd.Provider, cmd.ProviderEventId, cmd.EventType, cmd.Payload, It.IsAny<CancellationToken>()))
            .ReturnsAsync(audit);
        _store.Setup(s => s.CreateEventAsync(It.IsAny<WebhookEvent>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WebhookEvent?)null);

        // Act
        var result = await _handler.Handle(cmd, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(result.Value!.Duplicate);
        _processor.Verify(p => p.ProcessAsync(It.IsAny<WebhookEvent>(), It.IsAny<CancellationToken>()), Times.Never);
        _store.Verify(s => s.MarkProcessedAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task Handle_ProcessingFailure_MarksEventAsFailed()
    {
        // Arrange
        var cmd = new IngestWebhookEventCommand("github", "evt_fail", "push", """{"ref":"main"}""");
        var audit = new WebhookEventAudit
        {
            Provider = cmd.Provider,
            ProviderEventId = cmd.ProviderEventId,
            EventType = cmd.EventType,
            RawPayload = cmd.Payload
        };
        var createdEvent = new WebhookEvent
        {
            Id = 42,
            Provider = cmd.Provider,
            ProviderEventId = cmd.ProviderEventId,
            EventType = cmd.EventType,
            Payload = cmd.Payload
        };
        var error = Error.InternalError("Something went wrong");

        _store.Setup(s => s.AuditAsync(cmd.Provider, cmd.ProviderEventId, cmd.EventType, cmd.Payload, It.IsAny<CancellationToken>()))
            .ReturnsAsync(audit);
        _store.Setup(s => s.CreateEventAsync(It.IsAny<WebhookEvent>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdEvent);
        _processor.Setup(p => p.ProcessAsync(createdEvent, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(error));

        // Act
        var result = await _handler.Handle(cmd, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Something went wrong", result.Error!.Description);
        _store.Verify(s => s.MarkFailedAsync(42, "Something went wrong", It.IsAny<CancellationToken>()), Times.Once);
        _store.Verify(s => s.MarkProcessedAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
