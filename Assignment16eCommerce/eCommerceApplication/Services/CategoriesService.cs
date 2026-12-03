using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CategoriesService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoriesService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<Category>> GetAllCategoryAsync()
    {
        return await _categoryRepository.GetAllAsync();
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
