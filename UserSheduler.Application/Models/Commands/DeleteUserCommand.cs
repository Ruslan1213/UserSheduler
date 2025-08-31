using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record DeleteUserCommand(int Id) : ICommand<bool>;
