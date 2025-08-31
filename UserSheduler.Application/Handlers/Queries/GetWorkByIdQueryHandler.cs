using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Application.Handlers.Queries;

public class GetWorkByIdQueryHandler : IQueryHandler<GetWorkByIdQuery, WorkDto?>
{
    private readonly IRepository<Work> _workRepository;

    public GetWorkByIdQueryHandler(IRepository<Work> workRepository)
    {
        _workRepository = workRepository;
    }

    public async Task<WorkDto?> HandleAsync(GetWorkByIdQuery query, CancellationToken cancellationToken = default)
    {
        var work = await _workRepository.GetByIdAsync(query.Id);

        return work == null ? null :
            new WorkDto(
                work.Id,
                work.Title);
    }
}
