using UserSheduler.Domain.Models;

namespace UserSheduler.Domain.Interfaces.Repositories;

public interface IIterationRepositoty : IRepository<Iteration>
{
    Task<Iteration> GetLastIterationAsync();

    Task<int[]> GetPreviosIterationsAsync(int previosIterationsCount);
}
