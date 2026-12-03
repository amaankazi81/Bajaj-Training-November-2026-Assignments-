using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class SupplierService
{
    private readonly ICommonRepository<Supplier> _supplierRepository;

    public SupplierService(ICommonRepository<Supplier> supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<List<Supplier>> GetAllSupplierAsync()
    {
        return await _supplierRepository.GetAllAsync();
    }

    public async Task<Supplier> GetSupplierDetailsAsync(int supplierId)
    {
        return await _supplierRepository.GetDetailsAsync(supplierId);
    }

    public async Task<int> RegisterSupplier(Supplier supplier)
    {
        await _supplierRepository.InsertAsync(supplier);
        return await _supplierRepository.SaveChangeAsync();
    }

    public async Task<int> ModifySupplier(Supplier supplier)
    {
        await _supplierRepository.UpdateAsync(supplier);
        return await _supplierRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteSupplier(Supplier supplier)
    {
        await _supplierRepository.DeleteAsync(supplier);
        return await _supplierRepository.SaveChangeAsync();
    }
}
