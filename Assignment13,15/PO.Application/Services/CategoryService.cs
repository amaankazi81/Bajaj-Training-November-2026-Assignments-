using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class CategoryService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoryService(ICommonRepository<Category> categoryRepository)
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
        await _categoryRepository.InsertAsync(category);
        return await _categoryRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyCategory(Category category)
    {
        await _categoryRepository.UpdateAsync(category);
        return await _categoryRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteCategory(Category category)
    {
        await _categoryRepository.DeleteAsync(category);
        return await _categoryRepository.SaveChangeAsync();
    }
}
