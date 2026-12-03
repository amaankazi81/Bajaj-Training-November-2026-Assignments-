using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class InvoicesService
{
    private readonly ICommonRepository<Invoice> _invoiceRepository;

    public InvoicesService(ICommonRepository<Invoice> invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice> GetInvoiceDetailsAsync(int invoiceId)
    {
        return await _invoiceRepository.GetDetailsAsync(invoiceId);
    }

    public async Task<int> RegisterInvoice(Invoice invoice)
    {
        return await _invoiceRepository.AddAsync(invoice);
    }

    public async Task<int> ModifyInvoice(Invoice invoice)
    {
        return await _invoiceRepository.UpdateAsync(invoice);
    }

    public async Task<int> DeleteInvoice(int id)
    {
        return await _invoiceRepository.DeleteAsync(id);
    }
}
