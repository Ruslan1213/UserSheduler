using Microsoft.EntityFrameworkCore;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Domain.Models;

namespace UserSheduler.Infrastructure.Data.Repositories;

public class IterationRepositoty : Repository<Iteration>, IIterationRepositoty
{
    public IterationRepositoty(ProjectDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Method to get the last iteration.
    /// </summary>
    /// <returns>Last Iteration</returns>
    public async Task<Iteration> GetLastIterationAsync()
    {
        return await _dbSet
            .OrderByDescending(i => i.Id)
            .FirstAsync();
    }

    /// <summary>
    /// Get ids of previous iterations.
    /// </summary>
    /// <param name="previosIterationsCount"></param>
    /// <returns>Array of ints</returns>
    public async Task<int[]> GetPreviosIterationsAsync(int previosIterationsCount)
    {
        return await _dbSet
            .OrderByDescending(x => x.Id)
            .Select(x => x.Id)
            .Take(previosIterationsCount)
            .ToArrayAsync();
    }
}
