using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Queries;

public record GetPreviosIterationIdsQuery(int PreviosIterationCount) : IQuery<GetPreviosIterationIdsResult>;

public record GetPreviosIterationIdsResult(int[] IterationIds);
