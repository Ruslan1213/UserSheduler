using UserSheduler.Domain.DtoModels;
using UserSheduler.Domain.Models;

namespace UserSheduler.Domain.Interfaces.Repositories;

public interface IWorkRepository : IRepository<Work>
{
    Task<IEnumerable<WorkInfo>> GetAllInfoAsync(CancellationToken cancellationToken = default);

    Task CompleteWorksAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}
