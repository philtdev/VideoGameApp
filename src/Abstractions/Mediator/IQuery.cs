namespace VideoGameApp.Api.Abstractions.Mediator;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
