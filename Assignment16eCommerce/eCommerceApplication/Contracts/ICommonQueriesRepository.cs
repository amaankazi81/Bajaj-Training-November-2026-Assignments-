using eCommerce.Domain.ViewModels;

namespace eCommerce.Application.Contracts;

public interface ICommonQueriesRepository
{
    Task<List<YourCartVM>> GetAllCartItemAsync(int cartId);
}
