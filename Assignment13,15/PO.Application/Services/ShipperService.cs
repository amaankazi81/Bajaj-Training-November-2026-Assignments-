using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class ShipperService
{
    private readonly ICommonRepository<Shipper> _shipperRepository;

    public ShipperService(ICommonRepository<Shipper> shipperRepository)
    {
        _shipperRepository = shipperRepository;
    }

    public async Task<List<Shipper>> GetAllShipperAsync()
    {
        return await _shipperRepository.GetAllAsync();
    }

    public async Task<Shipper> GetShipperDetailsAsync(int shipperId)
    {
        return await _shipperRepository.GetDetailsAsync(shipperId);
    }

    public async Task<int> RegisterShipper(Shipper shipper)
    {
        await _shipperRepository.InsertAsync(shipper);
        return await _shipperRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyShipper(Shipper shipper)
    {
        await _shipperRepository.UpdateAsync(shipper);
        return await _shipperRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteShipper(Shipper shipper)
    {
        await _shipperRepository.DeleteAsync(shipper);
        return await _shipperRepository.SaveChangeAsync();
    }
}
