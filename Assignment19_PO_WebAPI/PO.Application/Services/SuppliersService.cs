using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class SuppliersService
{
    private readonly ICommonRepository<Supplier> _supplierRepository;

    public SuppliersService(ICommonRepository<Supplier> supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<List<Supplier>> GetAllSuppliersAsync()
    {
        return await _supplierRepository.GetAllAsync();
    }

    public async Task<Supplier> GetSupplierDetailsAsync(int supplierId)
    {
        return await _supplierRepository.GetDetailsAsync(supplierId);
    }

    public async Task<int> RegisterSupplier(Supplier supplier)
    {
        return await _supplierRepository.AddAsync(supplier);
    }

    public async Task<int> ModifySupplier(Supplier supplier)
    {
        return await _supplierRepository.UpdateAsync(supplier);
    }

    public async Task<int> DeleteSupplier(int id)
    {
        return await _supplierRepository.DeleteAsync(id);
    }
}
