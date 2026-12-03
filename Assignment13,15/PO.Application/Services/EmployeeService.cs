using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class EmployeeService
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeeService(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<Employee>> GetAllEmployeeAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee> GetEmployeeDetailsAsync(int employeeId)
    {
        return await _employeeRepository.GetDetailsAsync(employeeId);
    }

    public async Task<int> RegisterEmployee(Employee employee)
    {
        await _employeeRepository.InsertAsync(employee);
        return await _employeeRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyEmployee(Employee employee)
    {
        await _employeeRepository.UpdateAsync(employee);
        return await _employeeRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteEmployee(Employee employee)
    {
        await _employeeRepository.DeleteAsync(employee);
        return await _employeeRepository.SaveChangeAsync();
    }
}
