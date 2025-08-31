using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Application.Handlers.Commands;

public class CreateUserWorkHistoriesCommandHandler : ICommandHandler<CreateUserWorkHistoriesCommand, UserWorkHistoryCommandResult>
{
    private readonly IRepository<UserWorkHistory> _repository;

    public CreateUserWorkHistoriesCommandHandler(IRepository<UserWorkHistory> repository)
    {
        _repository = repository;
    }

    public async Task<UserWorkHistoryCommandResult> HandleAsync(
        CreateUserWorkHistoriesCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.UserWorkHistoryDto != null)
        {
            var userWorkHistories = new UserWorkHistory
            {
                UserId = command.UserWorkHistoryDto.UserId,
                WorkId = command.UserWorkHistoryDto.WorkId,
                IterationId = command.UserWorkHistoryDto.IterationId,
            };

            await _repository.AddAsync(userWorkHistories);
        }

        return new UserWorkHistoryCommandResult();
    }
}
