using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class ProductsService
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductsService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetailsAsync(int productId)
    {
        return await _productRepository.GetDetailsAsync(productId);
    }

    public async Task<int> RegisterProduct(Product product)
    {
        return await _productRepository.AddAsync(product);
    }

    public async Task<int> ModifyProduct(Product product)
    {
        return await _productRepository.UpdateAsync(product);
    }

    public async Task<int> DeleteProduct(int id)
    {
        return await _productRepository.DeleteAsync(id);
    }
}
