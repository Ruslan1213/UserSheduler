using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Queries;

public class GetUserIdForCreatedWorkQueryHandler : IQueryHandler<GetUserIdForCreatedWorkQuery, int?>
{
    private readonly IUserRepository _userRepository;

    public GetUserIdForCreatedWorkQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<int?> HandleAsync(GetUserIdForCreatedWorkQuery query, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetAvailableUserAsync(query.MaxWorksCountUserCount, cancellationToken);
    }
}
