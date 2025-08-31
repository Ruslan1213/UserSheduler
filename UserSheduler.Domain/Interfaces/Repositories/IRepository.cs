using System.Linq.Expressions;
using UserSheduler.Domain.Models;

namespace UserSheduler.Domain.Interfaces.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);

    Task<IEnumerable<T>> GetAllAsync();

    Task<IEnumerable<T>> FilterAsync(Expression<Func<T, bool>> expression);

    Task<bool> AnyAsync(Expression<Func<T, bool>> expression);

    Task<T> AddAsync(T entity);

    Task AddRangeAsync(IEnumerable<T> entity);

    void Update(T entity);

    void Delete(T entity);

    Task DeleteByIdAsync(int id);

    Task CommitAsync();
}
