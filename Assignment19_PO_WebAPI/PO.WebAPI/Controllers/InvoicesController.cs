using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly InvoicesService _invoicesService;

    public InvoicesController(InvoicesService invoicesService)
    {
        _invoicesService = invoicesService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAll()
    {
        return Ok(await _invoicesService.GetAllInvoicesAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Invoice>> Get(int id)
    {
        var invoice = await _invoicesService.GetInvoiceDetailsAsync(id);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Invoice>> Post(Invoice invoice)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _invoicesService.RegisterInvoice(invoice);
        return result > 0 ? CreatedAtAction(nameof(Get), new { id = invoice.InvoiceId }, invoice) : BadRequest();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Put(Invoice invoice)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _invoicesService.ModifyInvoice(invoice);
        return result > 0 ? NoContent() : BadRequest();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _invoicesService.DeleteInvoice(id);
        return result > 0 ? NoContent() : NotFound();
    }
}
