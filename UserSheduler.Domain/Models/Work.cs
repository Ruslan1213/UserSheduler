using UserSheduler.Domain.Enums;

namespace UserSheduler.Domain.Models;

public class Work : BaseEntity
{
    public string Title { get; set; } = null!;

    public WorkStatus State { get; set; }

    public WorkPriority Priority { get; set; }

    public List<UserWorkHistory>? UserWorkHistories { get; set; }
}
