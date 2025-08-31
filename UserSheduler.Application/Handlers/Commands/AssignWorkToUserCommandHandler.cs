using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Application.Handlers.Commands;

public class AssignWorkToUserCommandHandler : ICommandHandler<AssignWorkToUserCommand, AssignWorkToUserCommandResult>
{
    private readonly IMediator _mediator;

    public AssignWorkToUserCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<AssignWorkToUserCommandResult> HandleAsync(
        AssignWorkToUserCommand command, CancellationToken cancellationToken = default)
    {
        WorkStatus workStatus = WorkStatus.Waiting;
        UserWorkHistoryDto? userWorkHistoryDto = null;

        var userIdResult = await _mediator.SendQueryAsync<GetAvailableUserQuery, GetAvailableUserQueryResult>(
            new GetAvailableUserQuery(
                command.WorkId,
                command.MaxWorksCountUserCount,
                command.IterationId,
                command.PreviosIterationIds), cancellationToken);

        if (userIdResult.UserId.HasValue)
        {
            userWorkHistoryDto = new UserWorkHistoryDto(
                userIdResult.UserId.Value,
                command.WorkId,
                command.IterationId);
            workStatus = WorkStatus.InProgress;
        }

        return new AssignWorkToUserCommandResult(userWorkHistoryDto, workStatus);
    }
}
