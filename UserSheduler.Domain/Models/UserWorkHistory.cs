namespace UserSheduler.Domain.Models;

public class UserWorkHistory : BaseEntity
{
    public int UserId { get; set; }

    public int WorkId { get; set; }

    public int IterationId { get; set; }

    public Iteration Iteration { get; set; } = null!;

    public User User { get; set; } = null!;

    public Work Work { get; set; } = null!;
}
