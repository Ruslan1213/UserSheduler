using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Queries;

public class GetTotalUsersQueryHandler : IQueryHandler<GetTotalUsersQuery, int>
{
    private readonly IUserRepository _userRepository;

    public GetTotalUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<int> HandleAsync(GetTotalUsersQuery query, CancellationToken cancellationToken = default)
    {
        return _userRepository.GetTotalUsersAsync(cancellationToken);
    }
}
