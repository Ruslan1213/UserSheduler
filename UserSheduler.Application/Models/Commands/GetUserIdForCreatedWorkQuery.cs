using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Commands;

public record GetUserIdForCreatedWorkQuery(int IterationId, int MaxWorksCountUserCount) : IQuery<int?>;
