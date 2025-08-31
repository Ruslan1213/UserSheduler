using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Queries;

public class GetAvailableUserQueryHandler : IQueryHandler<GetAvailableUserQuery, GetAvailableUserQueryResult>
{
    private readonly IUserRepository _userRepository;

    public GetAvailableUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<GetAvailableUserQueryResult> HandleAsync(
        GetAvailableUserQuery query,
        CancellationToken cancellationToken = default)
    {
        var userId = await _userRepository.GetAvailableUserIdAsync(
            query.WorkId,
            query.WorksCount,
            query.CurrentIterationId,
            query.PreviosIterations,
            cancellationToken);

        return new GetAvailableUserQueryResult(userId);
    }
}
