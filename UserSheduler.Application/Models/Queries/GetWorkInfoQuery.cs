using Common.Mediator.Interfaces;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Application.Models.Queries;

public record GetWorkInfoQuery() : IQuery<GetWorkInfoQueryResult>;

public record GetWorkInfoQueryResult(IEnumerable<WorkInfoDto> Works);

public record WorkInfoDto(int Id, int TotalAssignedUsersCount, WorkStatus WorkStatus);
