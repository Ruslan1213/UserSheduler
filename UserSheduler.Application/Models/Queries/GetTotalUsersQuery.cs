using Common.Mediator.Interfaces;

namespace UserSheduler.Application.Models.Queries;

public record GetTotalUsersQuery() : IQuery<int>;
