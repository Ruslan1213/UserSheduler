using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record CompleteWorksCommand(IEnumerable<int> ids) : ICommand<CompleteWorksResult>;

public record CompleteWorksResult();
