using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record CreateIterationCommand(DateTime CreatedAt) : ICommand<CreateIterationCommandResult>;

public record CreateIterationCommandResult(int Id);
