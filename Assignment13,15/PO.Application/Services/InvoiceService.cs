using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class InvoiceService
{
    private readonly ICommonRepository<Invoice> _invoiceRepository;

    public InvoiceService(ICommonRepository<Invoice> invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<List<Invoice>> GetAllInvoiceAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice> GetInvoiceDetailsAsync(int invoiceId)
    {
        return await _invoiceRepository.GetDetailsAsync(invoiceId);
    }

    public async Task<int> RegisterInvoice(Invoice invoice)
    {
        await _invoiceRepository.InsertAsync(invoice);
        return await _invoiceRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyInvoice(Invoice invoice)
    {
        await _invoiceRepository.UpdateAsync(invoice);
        return await _invoiceRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteInvoice(Invoice invoice)
    {
        await _invoiceRepository.DeleteAsync(invoice);
        return await _invoiceRepository.SaveChangeAsync();
    }
}
