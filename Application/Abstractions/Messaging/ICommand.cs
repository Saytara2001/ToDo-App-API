using Domain.Shared;
using MediatR;

namespace Application.Abbstractions.Messaging
{
    public interface ICommand : IRequest<Result>
    {

    }

    public interface ICommand<TResponse> : IRequest<Result<TResponse>>
    {

    }

}
