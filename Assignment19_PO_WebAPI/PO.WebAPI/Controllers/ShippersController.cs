using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShippersController : ControllerBase
{
    private readonly ShippersService _shippersService;

    public ShippersController(ShippersService shippersService)
    {
        _shippersService = shippersService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Shipper>>> GetAll()
    {
        return Ok(await _shippersService.GetAllShippersAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Shipper>> Get(int id)
    {
        var shipper = await _shippersService.GetShipperDetailsAsync(id);
        return shipper is null ? NotFound() : Ok(shipper);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Shipper>> Post(Shipper shipper)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _shippersService.RegisterShipper(shipper);
        return result > 0 ? CreatedAtAction(nameof(Get), new { id = shipper.ShipperId }, shipper) : BadRequest();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Put(Shipper shipper)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _shippersService.ModifyShipper(shipper);
        return result > 0 ? NoContent() : BadRequest();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _shippersService.DeleteShipper(id);
        return result > 0 ? NoContent() : NotFound();
    }
}
