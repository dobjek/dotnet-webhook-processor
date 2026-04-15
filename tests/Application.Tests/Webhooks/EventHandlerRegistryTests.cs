using Application.Webhooks;
using Application.Webhooks.Handlers;

namespace Application.Tests.Webhooks;

[TestClass]
public class EventHandlerRegistryTests
{
    [TestMethod]
    public void Resolve_KnownEventType_ReturnsHandler()
    {
        // Arrange
        var handler = new StubEventHandler("order.completed");
        var registry = new EventHandlerRegistry([handler]);

        // Act
        var resolved = registry.Resolve("order.completed");

        // Assert
        Assert.IsNotNull(resolved);
        Assert.AreSame(handler, resolved);
    }

    [TestMethod]
    public void Resolve_UnknownEventType_ReturnsNull()
    {
        // Arrange
        var handler = new StubEventHandler("order.completed");
        var registry = new EventHandlerRegistry([handler]);

        // Act
        var resolved = registry.Resolve("unknown.event");

        // Assert
        Assert.IsNull(resolved);
    }

    [TestMethod]
    public void Resolve_CaseInsensitive_ReturnsHandler()
    {
        // Arrange
        var handler = new StubEventHandler("order.completed");
        var registry = new EventHandlerRegistry([handler]);

        // Act
        var resolved = registry.Resolve("ORDER.COMPLETED");

        // Assert
        Assert.IsNotNull(resolved);
        Assert.AreSame(handler, resolved);
    }

    [TestMethod]
    public void Resolve_MultipleHandlers_ReturnsCorrectOne()
    {
        // Arrange
        var orderHandler = new StubEventHandler("order.completed");
        var paymentHandler = new StubEventHandler("payment.failed");
        var registry = new EventHandlerRegistry([orderHandler, paymentHandler]);

        // Act
        var resolved = registry.Resolve("payment.failed");

        // Assert
        Assert.IsNotNull(resolved);
        Assert.AreSame(paymentHandler, resolved);
    }

    private sealed class StubEventHandler(string eventType) : IEventTypeHandler
    {
        public string EventType => eventType;

        public Task HandleAsync(WebhookEvent webhookEvent, CancellationToken ct)
            => Task.CompletedTask;
    }
}
