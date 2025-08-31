using Microsoft.EntityFrameworkCore;
using UserSheduler.Domain.DtoModels;
using UserSheduler.Domain.Enums;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Infrastructure.Data.Repositories;

public class WorkRepository : Repository<Work>, IWorkRepository
{
    private readonly ProjectDbContext _context;

    public WorkRepository(ProjectDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task CompleteWorksAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        await _context.Works
            .Where(w => ids.Contains(w.Id))
            .ExecuteUpdateAsync(u => u.SetProperty(user => user.State, WorkStatus.Completed));
    }

    /// <summary>
    /// Get all works info which are not completed ordered by priority.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>Works info state and id</returns>
    public async Task<IEnumerable<WorkInfo>> GetAllInfoAsync(CancellationToken cancellationToken = default)
    {
        var result = await _dbSet
            .Where(x => x.State != WorkStatus.Completed)
            .Select(x => new
            {
                Id = x.Id,
                State = x.State,
                Priority = x.Priority,
                UsersCount = x.UserWorkHistories!.Select(x => x.UserId).Distinct().Count()
            })
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.UsersCount)
            .Select(x => new WorkInfo
            {
                Id = x.Id,
                State = x.State,
                TotalAssignedUsersCount = x.UsersCount
            })
            .ToListAsync(cancellationToken);

        return result;
    }
}
