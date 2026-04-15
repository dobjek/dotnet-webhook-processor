namespace Api.Abstractions;

/// <summary>
/// Marker interface for Minimal API endpoint groups.
/// Implementations are auto-discovered and mapped at startup.
/// </summary>
public interface IEndpoint
{
    static abstract void Map(IEndpointRouteBuilder app);
}
