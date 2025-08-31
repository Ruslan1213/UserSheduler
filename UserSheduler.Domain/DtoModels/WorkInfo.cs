using UserSheduler.Domain.Enums;

namespace UserSheduler.Domain.DtoModels;

public class WorkInfo
{
    public int Id { get; set; }

    public int TotalAssignedUsersCount { get; set; }

    public WorkStatus State { get; set; }
}
