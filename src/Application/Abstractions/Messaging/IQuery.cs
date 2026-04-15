using Application.Common.Error;
using NanoMediator;

namespace Application.Abstractions.Messaging;

/// <summary>
/// Marker interface for queries that return a typed result.
/// </summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
