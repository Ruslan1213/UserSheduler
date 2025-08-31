using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;
using UserSheduler.Domain.Validators;

namespace UserSheduler.Application.Handlers.Commands
{
    public class UpdateWorkCommandHandler : ICommandHandler<UpdateWorkCommand, WorkDto>
    {
        private readonly IRepository<Work> _workRepository;

        public UpdateWorkCommandHandler(IRepository<Work> workRepository)
        {
            _workRepository = workRepository;
        }

        public async Task<WorkDto> HandleAsync(UpdateWorkCommand command, CancellationToken cancellationToken = default)
        {
            var work = await _workRepository.GetByIdAsync(command.Id) ??
            throw new NotFoundException($"Work with ID {command.Id} not found.");

            var userUpateCommand = new UpdateWorkCommand(
                work.Id,
                work.Title);

            if (userUpateCommand == command)
            {
                return new WorkDto(
                work.Id,
                work.Title);
            }

            var isWorkTitleExist = await _workRepository.AnyAsync(x => x.Id != command.Id && x.Title == command.Title);

            if (!WorkValidator.IsWorkValid(work))
            {
                throw new ApplicationValidationException($"Work with ID {command.Id} not valid.");
            }
            if (isWorkTitleExist)
            {
                throw new BadRequestException($"Work with title {command.Title} already exist.");
            }

            work.Title = command.Title;
            _workRepository.Update(work);
            await _workRepository.CommitAsync();

            return new WorkDto(
                work.Id,
                work.Title);
        }
    }
}
