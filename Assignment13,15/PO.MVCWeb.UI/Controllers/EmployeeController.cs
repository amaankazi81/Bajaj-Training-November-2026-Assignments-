using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class EmployeeController : Controller
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Employee> employees;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid employee ID.";
            employees = new List<Employee>();
        }
        else if (id.HasValue)
        {
            var employee = await _employeeService.GetEmployeeDetailsAsync(id.Value);
            employees = employee is null
                ? new List<Employee>()
                : new List<Employee> { employee };

            if (employee is null)
            {
                ViewData["ErrorMessage"] = $"No employee found with ID {id.Value}.";
            }
        }
        else
        {
            employees = await _employeeService.GetAllEmployeeAsync();
            if (employees.Count == 0)
            {
                ViewData["ErrorMessage"] = "No employees found.";
            }
        }

        return View(employees);
    }
}
