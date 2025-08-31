using UserSheduler.Domain.Interfaces;

namespace UserSheduler.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProjectDbContext _dbContext;

    public UnitOfWork(ProjectDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
