using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CartsService
{
    private readonly ICommonRepository<Cart> _cartRepository;

    public CartsService(ICommonRepository<Cart> cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<List<Cart>> GetAllCartAsync()
    {
        return await _cartRepository.GetAllAsync();
    }

    public async Task<Cart> GetCartDetailsAsync(int cartId)
    {
        return await _cartRepository.GetDetailsAsync(cartId);
    }

    public async Task<int> CreateNewCart(Cart cart)
    {   
        return await _cartRepository.AddAsync(cart);
    }

    public async Task<int> ModifyCart(Cart cart)
    {
        return await _cartRepository.UpdateAsync(cart);
    }

    public async Task<int> DeleteCart(int id)
    {
        return await _cartRepository.DeleteAsync(id);
    }
}
