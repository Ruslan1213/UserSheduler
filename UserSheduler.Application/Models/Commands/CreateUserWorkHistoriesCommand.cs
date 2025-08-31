using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record CreateUserWorkHistoriesCommand(
    UserWorkHistoryDto? UserWorkHistoryDto) :
ICommand<UserWorkHistoryCommandResult>;

public record UserWorkHistoryDto(int UserId, int WorkId, int IterationId);

public record UserWorkHistoryCommandResult();