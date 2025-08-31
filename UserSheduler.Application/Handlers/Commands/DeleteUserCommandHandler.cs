using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Application.Handlers.Commands;

public class DeleteUserCommandHandler : ICommandHandler<DeleteUserCommand, bool>
{
    private readonly IRepository<User> _userRepository;
    private readonly IMediator _mediator;

    public DeleteUserCommandHandler(IRepository<User> userRepository, IMediator mediator)
    {
        _mediator = mediator;
        _userRepository = userRepository;
    }

    public async Task<bool> HandleAsync(DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _userRepository.AnyAsync(u => u.Id == command.Id)
            .ContinueWith(async exists =>
            {
                if (!await exists)
                {
                    throw new NotFoundException($"User with ID {command.Id} not found.");
                }

                await _userRepository.DeleteByIdAsync(command.Id);
                await _userRepository.CommitAsync();

                return true;
            }, cancellationToken);

        return await result;
    }
}
