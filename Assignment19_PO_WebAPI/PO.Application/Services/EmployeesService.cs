using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class EmployeesService
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeesService(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee> GetEmployeeDetailsAsync(int employeeId)
    {
        return await _employeeRepository.GetDetailsAsync(employeeId);
    }

    public async Task<int> RegisterEmployee(Employee employee)
    {
        return await _employeeRepository.AddAsync(employee);
    }

    public async Task<int> ModifyEmployee(Employee employee)
    {
        return await _employeeRepository.UpdateAsync(employee);
    }

    public async Task<int> DeleteEmployee(int id)
    {
        return await _employeeRepository.DeleteAsync(id);
    }
}
