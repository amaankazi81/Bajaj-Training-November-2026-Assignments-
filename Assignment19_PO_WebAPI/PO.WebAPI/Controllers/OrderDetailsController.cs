using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderDetailsController : ControllerBase
{
    private readonly OrderDetailsService _orderDetailsService;

    public OrderDetailsController(OrderDetailsService orderDetailsService)
    {
        _orderDetailsService = orderDetailsService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderDetail>>> GetAll()
    {
        return Ok(await _orderDetailsService.GetAllOrderDetailsAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetail>> Get(int id)
    {
        var orderDetail = await _orderDetailsService.GetOrderDetailDetailsAsync(id);
        return orderDetail is null ? NotFound() : Ok(orderDetail);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDetail>> Post(OrderDetail orderDetail)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _orderDetailsService.RegisterOrderDetail(orderDetail);
        return result > 0 ? CreatedAtAction(nameof(Get), new { id = orderDetail.OrderDetailId }, orderDetail) : BadRequest();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Put(OrderDetail orderDetail)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _orderDetailsService.ModifyOrderDetail(orderDetail);
        return result > 0 ? NoContent() : BadRequest();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _orderDetailsService.DeleteOrderDetail(id);
        return result > 0 ? NoContent() : NotFound();
    }
}
