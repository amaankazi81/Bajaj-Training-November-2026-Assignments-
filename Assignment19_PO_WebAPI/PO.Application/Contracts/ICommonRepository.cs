using System.Linq.Expressions;

namespace PO.Application.Contracts;

public interface ICommonRepository<T>
{
    Task<List<T>> GetAllAsync();
    Task<PagedResult<T>> GetPagedAsync<TKey>(int pageNumber, int pageSize, Expression<Func<T, TKey>> sortSelector, bool descending);
    Task<T> GetDetailsAsync(int id);
    Task<int> AddAsync(T item);
    Task<int> UpdateAsync(T item);
    Task<int> DeleteAsync(int id);
}
