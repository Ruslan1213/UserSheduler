using Common.Mediator.Interfaces;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Application.Models.Commands;

public record CreateWorkCommand(
    string Title,
    WorkPriority Priority,
    int MaxWorksCountUserCount) : ICommand<CreateWorkDto>;

public record CreateWorkDto(int Id);
