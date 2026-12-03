using Microsoft.AspNetCore.Mvc;
using PO.Application.Contracts;
using PO.Application.Services;
using PO.Models;

namespace PO.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly CustomersService _customersService;

    public CustomersController(CustomersService customersService)
    {
        _customersService = customersService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<Customer>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string sortBy = "ContactName",
        [FromQuery] string sortDirection = "asc")
    {
        try
        {
            return Ok(await _customersService.GetCustomersPagedAsync(pageNumber, pageSize, sortBy, sortDirection));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<Customer>> Get(int id)
    {
        var customer = await _customersService.GetCustomerDetailsAsync(id);
        if (customer == null)
        {
            return NoContent();
        }
        else
        {
            return Ok(customer);
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Customer>> Post(Customer customer)
    {
        if (ModelState.IsValid)
        {
            int result = await _customersService.RegisterCustomer(customer);
            if (result > 0)
            {
                return CreatedAtAction("Get", new {id = customer.CustomerId}, customer);
            }
            else
            {
                return BadRequest(new
                {
                    Message = "Customer Registration Failed! PLease Retry!"
                });
            }
        }
        return BadRequest(new
        {
            Message = "Please check Model for one or more Validation"
        });
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Customer>> Put(Customer customer)
    {
        if (ModelState.IsValid)
        {
            int result = await _customersService.ModifyCustomer(customer);
            if (result > 0)
            {
                return NoContent();
            }
            else
            {
                return BadRequest(new
                {
                    Message = "Customer Update Failed! PLease Retry!"
                });
            }
        }
        return BadRequest(new
        {
            Message = "Please check Model for one or more Validation"
        });
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Customer>> Delte(int id)
    {
        int result = await _customersService.DeleteCustomer(id);
        if (result > 0)
        {
            return NoContent();
        }
        else
        {
            return BadRequest(new
            {
                Message = "Customer Delete Failed! PLease Retry!"
            });
        }
     }
}

