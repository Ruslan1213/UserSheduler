using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record UpdateUserCommand(int Id, string Name) : ICommand<UserDto>;

public record UserDto(int Id, string Name);