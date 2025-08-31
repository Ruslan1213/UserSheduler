namespace UserSheduler.Domain.Models;

public class Iteration : BaseEntity
{
    public DateTime CreatedAt { get; set; }

    public List<UserWorkHistory> UserWorks { get; set; } = null!;
}
