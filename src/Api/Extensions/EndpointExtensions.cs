using System.Reflection;
using Api.Abstractions;

namespace Api.Extensions;

/// <summary>
/// Auto-discovers and maps all IEndpoint implementations in the API assembly.
/// </summary>
public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        var endpointTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                        && t.GetInterfaces().Contains(typeof(IEndpoint)));

        foreach (var type in endpointTypes)
        {
            var method = type.GetMethod(
                nameof(IEndpoint.Map),
                BindingFlags.Static | BindingFlags.Public);

            method?.Invoke(null, [app]);
        }

        return app;
    }
}
