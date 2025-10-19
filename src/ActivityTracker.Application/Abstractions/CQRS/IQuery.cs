using MediatR;

namespace ActivityTracker.Application.Abstractions.CQRS;

public interface IQuery<out TResponse> : IRequest<TResponse> { }
