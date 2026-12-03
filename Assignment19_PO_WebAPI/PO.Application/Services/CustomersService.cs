using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class CustomersService
{
    private readonly ICommonRepository<Customer> _customerRepository;
    public CustomersService(ICommonRepository<Customer> customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public Task<List<Customer>> GetAllCustomersAsync()
    {
        return _customerRepository.GetAllAsync();
    }

    public async Task<PagedResult<Customer>> GetCustomersPagedAsync(int pageNumber, int pageSize, string sortBy, string sortDirection)
    {
        var descending = PaginationValidator.Validate(pageNumber, pageSize, sortBy, sortDirection, "CustomerId", "ContactName", "Phone", "Email", "Address", "City");

        return sortBy.ToLowerInvariant() switch
        {
            "customerid" => await _customerRepository.GetPagedAsync(pageNumber, pageSize, customer => customer.CustomerId, descending),
            "contactname" => await _customerRepository.GetPagedAsync(pageNumber, pageSize, customer => customer.ContactName, descending),
            "phone" => await _customerRepository.GetPagedAsync(pageNumber, pageSize, customer => customer.Phone, descending),
            "email" => await _customerRepository.GetPagedAsync(pageNumber, pageSize, customer => customer.Email, descending),
            "address" => await _customerRepository.GetPagedAsync(pageNumber, pageSize, customer => customer.Address, descending),
            "city" => await _customerRepository.GetPagedAsync(pageNumber, pageSize, customer => customer.City, descending),
            _ => throw new ArgumentException($"Unsupported sort field '{sortBy}'.", nameof(sortBy))
        };
    }

    public async Task<Customer> GetCustomerDetailsAsync(int customerId)
    {
        return await _customerRepository.GetDetailsAsync(customerId);
    }

    public async Task<int> RegisterCustomer(Customer customer)
    {
        return await _customerRepository.AddAsync(customer);
    }

    public async Task<int> ModifyCustomer(Customer customer)
    {
        return await _customerRepository.UpdateAsync(customer);
    }

    public async Task<int> DeleteCustomer(int id)
    {
        return await _customerRepository.DeleteAsync(id);
    }
}