using eCommerce.Application.Contracts;
using eCommerce.Domain.ViewModels;

namespace eCommerce.Application.Services;

public class CommonQueriesServices (ICommonQueriesRepository _commonQueriesRepository)
{
    public async Task<List<YourCartVM>> GetYourCartItemsAsync(int cartId)
    {
        return await _commonQueriesRepository.GetAllCartItemAsync(cartId);
    }
}
