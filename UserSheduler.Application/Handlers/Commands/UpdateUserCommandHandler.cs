using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSheduler.Application.Extensions;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;
using UserSheduler.Domain.Validators;

namespace UserSheduler.Application.Handlers.Commands;

public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, UserDto>
{
    private readonly IRepository<User> _userRepository;

    public UpdateUserCommandHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> HandleAsync(UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        var isWorkExist = await _userRepository.AnyAsync(x => x.Name == command.Name && x.Id != command.Id);

        if (isWorkExist)
        {
            throw new BadRequestException($"User name - {command.Name} already exist");
        }

        var user = await _userRepository.GetByIdAsync(command.Id) ??
            throw new NotFoundException($"User with ID {command.Id} not found.");

        var userUpateCommand = user.ToUpdateCommand();
        var result = new UserDto(user.Id, user.Name);

        if (userUpateCommand == command)
        {
            return result;
        }

        user = command.UpdateUserFromCommand(user);

        if (!UserValidator.IsUserValid(user))
        {
            throw new ApplicationValidationException($"User with ID {command.Id} not valid.");
        }
        _userRepository.Update(user);
        await _userRepository.CommitAsync();

        return new UserDto(user.Id, user.Name);
    }
}
