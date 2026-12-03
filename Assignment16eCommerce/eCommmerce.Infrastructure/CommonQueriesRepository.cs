using eCommerce.Application.Contracts;
using eCommerce.DAL;
using eCommerce.Domain.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.Infrastructure;

public class CommonQueriesRepository : ICommonQueriesRepository
{
    private readonly eCommerceDbContext _eCommerceDbContext;

    public CommonQueriesRepository(eCommerceDbContext eCommerceDbContext)
    {
        _eCommerceDbContext = eCommerceDbContext;
    }

    public async Task<List<YourCartVM>> GetAllCartItemAsync(int cartId)
    {
        var YourCartItems = from cart in _eCommerceDbContext.Carts
                            join
                            cartItem in _eCommerceDbContext.CartItems
                            on cart.CartId equals cartItem.CartId
                            join
                            product in _eCommerceDbContext.Products
                            on cartItem.ProductId equals product.ProductId
                            join
                            category in _eCommerceDbContext.Categories
                            on product.CategoryId equals category.CategoryId
                            where cart.CartId == cartId
                            select new YourCartVM
                            {
                                CartId = cartId,
                                CartItemId = cartItem.CartItemId,
                                CategoryName = category.CategoryName,
                                ProductName = product.ProductName,
                                Price = product.UnitPrice,
                                Discount = product.Discount,
                                Quantity = cartItem.Quantity,
                                Size = cartItem.Size,
                                Picture = product.Picture
                            };
        return await YourCartItems.ToListAsync();
    }
}
