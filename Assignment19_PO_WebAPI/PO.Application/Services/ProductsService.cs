using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class ProductsService
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductsService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public Task<List<Product>> GetAllProductsAsync()
    {
        return _productRepository.GetAllAsync();
    }

    public async Task<PagedResult<Product>> GetProductsPagedAsync(int pageNumber, int pageSize, string sortBy, string sortDirection)
    {
        var descending = PaginationValidator.Validate(pageNumber, pageSize, sortBy, sortDirection, "ProductId", "ProductName", "UnitPrice", "UnitsInStock");

        return sortBy.ToLowerInvariant() switch
        {
            "productid" => await _productRepository.GetPagedAsync(pageNumber, pageSize, product => product.ProductId, descending),
            "productname" => await _productRepository.GetPagedAsync(pageNumber, pageSize, product => product.ProductName, descending),
            "unitprice" => await _productRepository.GetPagedAsync(pageNumber, pageSize, product => product.UnitPrice, descending),
            "unitsinstock" => await _productRepository.GetPagedAsync(pageNumber, pageSize, product => product.UnitsInStock, descending),
            _ => throw new ArgumentException($"Unsupported sort field '{sortBy}'.", nameof(sortBy))
        };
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
