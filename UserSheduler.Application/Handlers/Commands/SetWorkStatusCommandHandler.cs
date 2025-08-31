using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Commands;

public class SetWorkStatusCommandHandler : ICommandHandler<SetWorkStatusCommand, bool>
{
    private readonly IWorkRepository _workRepository;

    public SetWorkStatusCommandHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    public async Task<bool> HandleAsync(SetWorkStatusCommand command, CancellationToken cancellationToken = default)
    {
        var work = await _workRepository.GetByIdAsync(command.WorkId);

        if (work != null && work.State != command.WorkStatus)
        {
            work.State = command.WorkStatus;
            _workRepository.Update(work);

            return true;
        }

        return false;
    }
}
