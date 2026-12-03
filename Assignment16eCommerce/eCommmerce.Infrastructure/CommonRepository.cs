using eCommerce.Application.Contracts;
using eCommerce.DAL;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.Infrastructure;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly eCommerceDbContext _dbContext;

    public CommonRepository(eCommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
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

