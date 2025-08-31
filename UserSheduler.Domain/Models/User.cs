namespace UserSheduler.Domain.Models;

public class User : BaseEntity
{
    public string Name { get; set; } = null!;

    public IEnumerable<UserWorkHistory>? UserWorkHistories { get; set; }
}
