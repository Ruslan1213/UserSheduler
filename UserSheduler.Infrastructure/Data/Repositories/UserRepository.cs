using Microsoft.EntityFrameworkCore;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Infrastructure.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    private readonly ProjectDbContext _context;

    public UserRepository(ProjectDbContext context) : base(context)
    {
        _context = context;
    }

    /// <summary>
    /// Method to get an available user for the work assignment.
    /// </summary>
    /// <param name="workId">Current work id</param>
    /// <param name="worksCountLimit">>Limit of works for user</param>
    /// <param name="currentIterationId">Current iteration id</param>
    /// <param name="previousIterations">Last iterations which needs avoid</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<int?> GetAvailableUserIdAsync(
        int workId,
        int worksCountLimit,
        int currentIterationId,
        int[] previousIterations,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Select(u => new
            {
                User = u,
                // Count of all assignments for the work
                TotalAssignments = u.UserWorkHistories!
                    .Count(h => h.WorkId == workId),
                // Is assigned in any of the previous iterations
                IsHasInPreviousIterations = u.UserWorkHistories!
                    .Any(h => h.WorkId == workId && previousIterations.Contains(h.IterationId)),
                // Count of assignments in the current iteration
                CurrentIterationAssignments = u.UserWorkHistories!
                    .Count(h => h.IterationId == currentIterationId)
            })
            .Where(x => !x.IsHasInPreviousIterations && x.CurrentIterationAssignments < worksCountLimit)
            .OrderBy(x => x.CurrentIterationAssignments) // Then priority to those with fewer assignments in the current iteration
            .ThenBy(x => x.TotalAssignments)
            .ThenBy(x => Guid.NewGuid())
            .Select(x => new { UserId = x.User.Id })
            .FirstOrDefaultAsync(cancellationToken);

        return user?.UserId;
    }

    /// <summary>
    /// Get an available user who has less than maxJobLimit works for new work.
    /// </summary>
    /// <param name="maxJobLimit">Limit of works for user</param>
    /// <param name="cancellationToken">Token for cancel the job</param>
    /// <returns>User id if user exist or null if does not</returns>
    public async Task<int?> GetAvailableUserAsync(int maxJobLimit, CancellationToken cancellationToken = default)
    {
        var query = from u in _context.Users
                    let currentIterationId = _context.Iterations
                        .OrderByDescending(i => i.Id)
                        .Select(i => i.Id)
                        .FirstOrDefault()
                    join h in _context.UserWorkHistories on u.Id equals h.UserId into userHistories
                    select new
                    {
                        UserId = u.Id,
                        CurrentJobCount = userHistories.Count(h => h.IterationId == currentIterationId)
                    } into userWithJobCount
                    where userWithJobCount.CurrentJobCount < maxJobLimit
                    select userWithJobCount;

        var result = await query.FirstOrDefaultAsync(cancellationToken);

        return result?.UserId;
    }

    public Task<int> GetTotalUsersAsync(CancellationToken cancellationToken = default)
    {
        return _context.Users.CountAsync(cancellationToken);
    }
}
