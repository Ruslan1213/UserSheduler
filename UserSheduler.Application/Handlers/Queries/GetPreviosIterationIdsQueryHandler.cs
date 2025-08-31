using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Queries;

public class GetPreviosIterationIdsQueryHandler : IQueryHandler<GetPreviosIterationIdsQuery, GetPreviosIterationIdsResult>
{
    private readonly IIterationRepositoty _iterationRepositoty;

    public GetPreviosIterationIdsQueryHandler(IIterationRepositoty iterationRepositoty)
    {
        _iterationRepositoty = iterationRepositoty;
    }

    public async Task<GetPreviosIterationIdsResult> HandleAsync(GetPreviosIterationIdsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await _iterationRepositoty.GetPreviosIterationsAsync(query.PreviosIterationCount);

        return new GetPreviosIterationIdsResult(result);
    }
}
