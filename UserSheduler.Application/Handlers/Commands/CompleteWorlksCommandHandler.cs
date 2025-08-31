using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;

namespace UserSheduler.Application.Handlers.Commands
{
    internal class CompleteWorlksCommandHandler : ICommandHandler<CompleteWorksCommand, CompleteWorksResult>
    {
        private readonly IWorkRepository _workRepository;

        public CompleteWorlksCommandHandler(IWorkRepository workRepository)
        {
            _workRepository = workRepository;
        }

        public async Task<CompleteWorksResult> HandleAsync(CompleteWorksCommand command, CancellationToken cancellationToken = default)
        {
            await _workRepository.CompleteWorksAsync(command.ids, cancellationToken);

            return new CompleteWorksResult();

        }
    }
}
