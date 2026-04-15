using Application.Webhooks.Handlers;
using Microsoft.Extensions.DependencyInjection;
using NanoMediator;

namespace Application;

/// <summary>
/// Registers Application layer services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // NanoMediator — scans this assembly for IRequestHandler<,> implementations
        services.AddNanoMediator(typeof(DependencyInjection).Assembly);

        // Event handler registry — collects all IEventTypeHandler implementations
        services.AddSingleton<EventHandlerRegistry>();

        // Register individual event type handlers (add new handlers here)
        services.AddSingleton<IEventTypeHandler, OrderCompletedHandler>();
        services.AddSingleton<IEventTypeHandler, PaymentFailedHandler>();

        return services;
    }
}
