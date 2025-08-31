using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record UpdateWorkCommand(int Id, string Title) : ICommand<WorkDto>;

public record WorkDto(int Id, string Title);
