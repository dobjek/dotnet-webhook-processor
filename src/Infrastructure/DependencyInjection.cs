using Application.Abstractions.Webhooks;
using Application.Webhooks.Handlers;
using Infrastructure.Webhooks;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IWebhookSignatureValidator, HmacSignatureValidator>();
        services.AddSingleton<IWebhookEventStore, InMemoryWebhookEventStore>();

        // Event type handlers (add new handlers here)
        services.AddSingleton<IEventTypeHandler, OrderCompletedHandler>();
        services.AddSingleton<IEventTypeHandler, PaymentFailedHandler>();
        services.AddSingleton<EventHandlerRegistry>();

        return services;
    }
}
