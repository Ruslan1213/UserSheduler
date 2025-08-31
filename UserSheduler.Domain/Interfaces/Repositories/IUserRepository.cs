using UserSheduler.Domain.Models;

namespace UserSheduler.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<int> GetTotalUsersAsync(CancellationToken cancellationToken = default);
    Task<int?> GetAvailableUserIdAsync(
        int workId,
        int worksCountLimit,
        int currentIterationId,
        int[] previosIterations,
        CancellationToken cancellationToken = default);

    Task<int?> GetAvailableUserAsync(int maxJobLimit, CancellationToken cancellationToken = default);
}
