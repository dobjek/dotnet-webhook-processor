using Application.Common.Error;
using NanoMediator;

namespace Application.Abstractions.Messaging;

/// <summary>
/// Marker interface for commands that return a typed result.
/// </summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

/// <summary>
/// Marker interface for commands that return a void result.
/// </summary>
public interface ICommand : IRequest<Result>;
