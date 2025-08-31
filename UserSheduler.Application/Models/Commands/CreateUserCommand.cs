using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record CreateUserCommand(string Name) : ICommand<CreateUserDto>;

public record CreateUserDto(int Id);
