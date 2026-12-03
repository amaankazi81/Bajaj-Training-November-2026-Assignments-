using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class ShippersService
{
    private readonly ICommonRepository<Shipper> _shipperRepository;

    public ShippersService(ICommonRepository<Shipper> shipperRepository)
    {
        _shipperRepository = shipperRepository;
    }

    public async Task<List<Shipper>> GetAllShippersAsync()
    {
        return await _shipperRepository.GetAllAsync();
    }

    public async Task<Shipper> GetShipperDetailsAsync(int shipperId)
    {
        return await _shipperRepository.GetDetailsAsync(shipperId);
    }

    public async Task<int> RegisterShipper(Shipper shipper)
    {
        return await _shipperRepository.AddAsync(shipper);
    }

    public async Task<int> ModifyShipper(Shipper shipper)
    {
        return await _shipperRepository.UpdateAsync(shipper);
    }

    public async Task<int> DeleteShipper(int id)
    {
        return await _shipperRepository.DeleteAsync(id);
    }
}
