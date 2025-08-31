using Common.Mediator.Interfaces;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Application.Models.Commands;

public record SetWorkStatusCommand(int WorkId, WorkStatus CurrentStatus, WorkStatus WorkStatus) : ICommand<bool>;
