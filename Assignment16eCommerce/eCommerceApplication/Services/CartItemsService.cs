using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CartItemsService
{
    private readonly ICommonRepository<CartItem> _cartItemRepository;

    public CartItemsService(ICommonRepository<CartItem> cartItemRepository)
    {
        _cartItemRepository = cartItemRepository;
    }


    public async Task<IEnumerable<CartItem>> GetCartItemsByCartIdAsync(int cartId)
    {
        return (await _cartItemRepository.GetAllAsync()).Where(ci => ci.CartId == cartId);
    }

    public async Task<int> AddNewCartItem(CartItem cartItem)
    {
        return await _cartItemRepository.AddAsync(cartItem);
    }

    public async Task<int> RemoveCartItem(int cartItemId)
    {
        return await _cartItemRepository.DeleteAsync(cartItemId);
    }

    public async Task<bool> UpdateCartItemQuantityAsync(int cartId, int cartItemId, int quantity)
    {
        var cartItem = (await GetCartItemsByCartIdAsync(cartId))
            .FirstOrDefault(item => item.CartItemId == cartItemId);
        if (cartItem == null)
        {
            return false;
        }

        cartItem.Quantity = quantity;
        return await _cartItemRepository.UpdateAsync(cartItem) > 0;
    }

    public async Task<int> EmptyCartAsync(int cartId)
    {
        var cartItems = await GetCartItemsByCartIdAsync(cartId);
        var deletedCount = 0;

        foreach (var cartItem in cartItems)
        {
            deletedCount += await RemoveCartItem(cartItem.CartItemId);
        }

        return deletedCount;
    }
}
