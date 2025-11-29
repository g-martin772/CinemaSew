using System.Linq.Expressions;

namespace Cinema.Domain.Repositories.Interfaces;

public interface IAsyncRepository<T> where T : class
{
    Task<T> CreateAsync(T t);
    Task<List<T>> CreateRangeAsync(List<T> list);
    Task UpdateAsync(T t) ;
    Task UpdateRangeAsync(List<T> list) ;
    Task<T?> ReadAsync(Guid id);
    Task<List<T>> ReadAsync(int start, int count);
    Task<List<T>> ReadAsync(Expression<Func<T, bool>> predicate);
    Task<List<T>> ReadAllAsync();
    Task DeleteAsync(T t);
}