using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Application.Handlers.Commands;

public class CreateIterationCommandHandler : ICommandHandler<CreateIterationCommand, CreateIterationCommandResult>
{
    private readonly IIterationRepositoty _iterationRepositoty;

    public CreateIterationCommandHandler(IIterationRepositoty iterationRepositoty)
    {
        _iterationRepositoty = iterationRepositoty;
    }

    public async Task<CreateIterationCommandResult> HandleAsync(CreateIterationCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _iterationRepositoty.AddAsync(new Iteration
        {
            CreatedAt = command.CreatedAt
        });

        await _iterationRepositoty.CommitAsync();

        return new CreateIterationCommandResult(result.Id);
    }
}
