using Common.Mediator.Interfaces;
using UserSheduler.Application.Models.Commands;

namespace UserSheduler.Application.Models.Queries;

public record GetWorkByIdQuery(int Id) : IQuery<WorkDto?>;
