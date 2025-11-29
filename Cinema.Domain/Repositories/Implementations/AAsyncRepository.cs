using System.Linq.Expressions;
using Cinema.Domain.Repositories.Interfaces;
using Cinema.Model;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Domain.Repositories.Implementations;

public abstract class AAsyncRepository<T>(
    MovieContext context) : IAsyncRepository<T> where T : class
{
    protected readonly DbContext _context = context;
    protected readonly DbSet<T> _table = context.Set<T>();
    
    // public Task<T> CreateAsync(T t)
    // {
    //     _table.Add(t);
    //     return _context.SaveChangesAsync().ContinueWith(_ => t);
    // }
    
    public async Task<T> CreateAsync(T t)
    {
        _table.Add(t);
        await _context.SaveChangesAsync();
        return t;
    }

    public async Task<List<T>> CreateRangeAsync(List<T> list)
    {
        _table.AddRange(list);
        await _context.SaveChangesAsync();
        return list;
    }

    public async Task UpdateAsync(T t)
    {
        _table.Update(t);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateRangeAsync(List<T> list)
    {
        _table.UpdateRange(list);
        await _context.SaveChangesAsync();
    }

    public async Task<T?> ReadAsync(Guid id)
    {
        return await _table.FindAsync(id);
    }

    public Task<List<T>> ReadAsync(int start, int count) => 
         _table.Skip(start).Take(count).ToListAsync();

    public async Task<List<T>> ReadAsync(Expression<Func<T, bool>> predicate)
    {
        return await _table.Where(predicate).ToListAsync();
    }

    public async Task<List<T>> ReadAllAsync()
    {
        return await _table.ToListAsync();
    }

    public async Task DeleteAsync(T t)
    {
        _table.Remove(t);
        await _context.SaveChangesAsync();
    }
}