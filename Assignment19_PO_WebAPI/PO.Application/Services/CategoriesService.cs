using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class CategoriesService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoriesService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<List<Category>> GetAllCategoriesAsync()
    {
        return _categoryRepository.GetAllAsync();
    }

    public async Task<PagedResult<Category>> GetCategoriesPagedAsync(int pageNumber, int pageSize, string sortBy, string sortDirection)
    {
        var descending = PaginationValidator.Validate(pageNumber, pageSize, sortBy, sortDirection, "CategoryId", "CategoryName", "Description");

        return sortBy.ToLowerInvariant() switch
        {
            "categoryid" => await _categoryRepository.GetPagedAsync(pageNumber, pageSize, category => category.CategoryId, descending),
            "categoryname" => await _categoryRepository.GetPagedAsync(pageNumber, pageSize, category => category.CategoryName, descending),
            "description" => await _categoryRepository.GetPagedAsync(pageNumber, pageSize, category => category.Description, descending),
            _ => throw new ArgumentException($"Unsupported sort field '{sortBy}'.", nameof(sortBy))
        };
    }

    public async Task<Category> GetCategoryDetailsAsync(int categoryId)
    {
        return await _categoryRepository.GetDetailsAsync(categoryId);
    }

    public async Task<int> RegisterCategory(Category category)
    {
        return await _categoryRepository.AddAsync(category);
    }

    public async Task<int> ModifyCategory(Category category)
    {
        return await _categoryRepository.UpdateAsync(category);
    }

    public async Task<int> DeleteCategory(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }
}
