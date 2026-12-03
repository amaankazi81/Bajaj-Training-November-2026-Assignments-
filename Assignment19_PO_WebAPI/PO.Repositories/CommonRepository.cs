using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.DAL;

namespace PO.Repositories;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly WebAPIDbContext _dbContext;

    public CommonRepository(WebAPIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
    }

    public async Task<PagedResult<T>> GetPagedAsync<TKey>(int pageNumber, int pageSize, System.Linq.Expressions.Expression<Func<T, TKey>> sortSelector, bool descending)
    {
        var query = _dbContext.Set<T>().AsNoTracking();
        var totalCount = await query.CountAsync();
        var skip = checked((pageNumber - 1) * pageSize);
        var orderedQuery = descending
            ? query.OrderByDescending(sortSelector)
            : query.OrderBy(sortSelector);
        var items = await orderedQuery
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<T>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<T> GetDetailsAsync(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    public async Task<int> AddAsync(T item)
    {
        await _dbContext.Set<T>().AddAsync(item);
        return await _dbContext.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(T item)
    {
        _dbContext.Entry(item).State = EntityState.Modified;
        return await _dbContext.SaveChangesAsync();
    }

    public async Task<int> DeleteAsync(int id)
    {
        var entity = await _dbContext.Set<T>().FindAsync(id);
        if (entity == null)
        {
            return 0;
        }
        _dbContext.Set<T>().Remove(entity);
        return await _dbContext.SaveChangesAsync();
    }
}
