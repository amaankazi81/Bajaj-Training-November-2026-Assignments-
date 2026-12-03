using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class ProductService
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductService(ICommonRepository<Product> productRepository)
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
        await _productRepository.InsertAsync(product);
        return await _productRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyProduct(Product product)
    {
        await _productRepository.UpdateAsync(product);
        return await _productRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteProduct(Product product)
    {
        await _productRepository.DeleteAsync(product);
        return await _productRepository.SaveChangeAsync();
    }
}
