using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;

namespace EmployeeManagement.Api.Controllers;

/// <summary>
/// HTTP endpoints for employee management.
/// </summary>
[Route("api/employees")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    /// <summary>
    /// Initializes the controller with the employee service.
    /// </summary>
    /// <param name="employeeService">Employee service instance.</param>
    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    /// <summary>
    /// Returns all registered employees.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ServiceResponse<List<Employee>>>> GetEmployees()
    {
        return Ok(await _employeeService.GetEmployeesAsync());
    }

    /// <summary>
    /// Returns an employee by its unique identifier.
    /// </summary>
    /// <param name="id">Unique employee identifier.</param>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceResponse<Employee>>> GetEmployeeById(int id)
    {
        return Ok(await _employeeService.GetEmployeeByIdAsync(id));
    }

    /// <summary>
    /// Registers a new employee.
    /// </summary>
    /// <param name="newEmployee">Data of the employee to create.</param>
    [HttpPost]
    public async Task<ActionResult<ServiceResponse<List<Employee>>>> CreateEmployee(Employee newEmployee)
    {
        return Ok(await _employeeService.CreateEmployeeAsync(newEmployee));
    }

    /// <summary>
    /// Updates an existing employee.
    /// </summary>
    /// <param name="updatedEmployee">Updated employee data.</param>
    [HttpPut]
    public async Task<ActionResult<ServiceResponse<List<Employee>>>> UpdateEmployee(Employee updatedEmployee)
    {
        return Ok(await _employeeService.UpdateEmployeeAsync(updatedEmployee));
    }

    /// <summary>
    /// Deactivates an employee by setting <c>IsActive</c> to <c>false</c>.
    /// </summary>
    /// <param name="id">Unique identifier of the employee to deactivate.</param>
    [HttpPut("{id:int}/deactivate")]
    public async Task<ActionResult<ServiceResponse<List<Employee>>>> DeactivateEmployee(int id)
    {
        return Ok(await _employeeService.DeactivateEmployeeAsync(id));
    }

    /// <summary>
    /// Deletes an employee by its unique identifier.
    /// </summary>
    /// <param name="id">Unique identifier of the employee to delete.</param>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ServiceResponse<List<Employee>>>> DeleteEmployee(int id)
    {
        return Ok(await _employeeService.DeleteEmployeeAsync(id));
    }
}
