using Common.Mediator.Interfaces;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Application.Models.Commands;

public record AssignWorkToUserCommand(
    int WorkId,
    int IterationId,
    int MaxWorksCountUserCount,
    int[] PreviosIterationIds) : ICommand<AssignWorkToUserCommandResult>;

public record AssignWorkToUserCommandResult(UserWorkHistoryDto? UserWorkHistoryDto, WorkStatus Status);
