using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Queries;

public class GetWorkIdsQueryHandler :
    IQueryHandler<GetWorkInfoQuery, GetWorkInfoQueryResult>
{
    private readonly IWorkRepository _workRepository;

    public GetWorkIdsQueryHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    public async Task<GetWorkInfoQueryResult> HandleAsync(
        GetWorkInfoQuery query,
        CancellationToken cancellationToken = default)
    {
        var result = await _workRepository.GetAllInfoAsync(cancellationToken);

        return new GetWorkInfoQueryResult(
            result.Select(w => new WorkInfoDto(w.Id, w.TotalAssignedUsersCount, w.State)));
    }
}
