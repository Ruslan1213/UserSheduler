using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Enums;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;
using UserSheduler.Domain.Validators;

namespace UserSheduler.Application.Handlers.Commands;

public class CreateWorkCommandHandler : ICommandHandler<CreateWorkCommand, CreateWorkDto>
{
    private readonly IMediator _mediator;
    private readonly IRepository<Work> _workRepository;
    private readonly IIterationRepositoty _iterationRepositoty;

    public CreateWorkCommandHandler(
        IMediator mediator,
        IRepository<Work> workRepository,
        IIterationRepositoty iterationRepositoty)
    {
        _mediator = mediator;
        _workRepository = workRepository;
        _iterationRepositoty = iterationRepositoty;
    }

    public async Task<CreateWorkDto> HandleAsync(CreateWorkCommand command, CancellationToken cancellationToken = default)
    {
        var work = new Work
        {
            Title = command.Title,
            Priority = command.Priority,
        };

        var isTitleExist = await _workRepository.AnyAsync(x => x.Title == command.Title);

        if (!WorkValidator.IsWorkValid(work))
        {
            throw new ApplicationValidationException("Work is not valid");
        }
        if (isTitleExist)
        {
            throw new BadRequestException($"Work with title - {command.Title} already exist");
        }

        var iteration = await _iterationRepositoty.GetLastIterationAsync();
        var userId = await _mediator.SendQueryAsync<GetUserIdForCreatedWorkQuery, int?>
            (new GetUserIdForCreatedWorkQuery(iteration.Id, command.MaxWorksCountUserCount), cancellationToken);
        PrepareWork(userId, work, iteration);
        var result = await _workRepository.AddAsync(work);
        await _workRepository.CommitAsync();

        return new CreateWorkDto(result.Id);
    }

    private void PrepareWork(int? userId, Work work, Iteration iteration)
    {
        if (userId.HasValue)
        {
            work.UserWorkHistories ??= [];

            work.UserWorkHistories.Add(new UserWorkHistory
            {
                UserId = userId.Value,
                WorkId = work.Id,
                Iteration = iteration,
            });

            work.State = WorkStatus.InProgress;
        }
        else
        {
            work.State = WorkStatus.Waiting;
        }
    }
}
