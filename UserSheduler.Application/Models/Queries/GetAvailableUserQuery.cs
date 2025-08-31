using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Queries;

public record GetAvailableUserQuery(
    int WorkId,
    int WorksCount,
    int CurrentIterationId,
    int[] PreviosIterations) : IQuery<GetAvailableUserQueryResult>;

public record GetAvailableUserQueryResult(int? UserId);