using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSheduler.Application.Extensions;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;
using UserSheduler.Domain.Validators;

namespace UserSheduler.Application.Handlers.Commands;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, CreateUserDto>
{
    private readonly IRepository<User> _userRepository;

    public CreateUserCommandHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<CreateUserDto> HandleAsync(CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var isUserNameExist = await _userRepository.AnyAsync(x => x.Name == command.Name);

        if (isUserNameExist)
        {
            throw new BadRequestException($"User name - {command.Name} already exist");
        }

        var user = command.ToDomainModel();
        var isUserValid = UserValidator.IsUserValid(user);

        if (!isUserValid)
        {
            throw new ApplicationValidationException("User is not valid");
        }

        var result = await _userRepository.AddAsync(user);
        await _userRepository.CommitAsync();

        return new CreateUserDto(result.Id);
    }
}
